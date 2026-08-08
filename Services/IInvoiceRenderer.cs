using RazorLight;
using server.Models;
using System.Text;
using System.Text.Json;

namespace server.Services;

public interface IInvoiceRenderer
{
    Task<string> RenderAsync(
        InvoiceNew invoice,
        string templateHtml,
        List<InvoiceColumnConfiguration>? columns);
}

public abstract class BaseInvoiceRenderer : IInvoiceRenderer
{
    protected readonly IWebHostEnvironment _env;
    protected readonly InvoicePaginator _paginator;
    protected readonly RazorLightEngine _razor;
    protected readonly IQrCodeService _qrCodeService ;


    protected BaseInvoiceRenderer(
        IWebHostEnvironment env,
        InvoicePaginator invoicePaginator,
        RazorLightEngine razor,
        IQrCodeService qrCodeService)
    {
        _env = env;
        _paginator = invoicePaginator;
        _razor = razor;
        _qrCodeService = qrCodeService;
    }

    public virtual async Task<string> RenderAsync(
        InvoiceNew invoice,
        string templateHtml,
        List<InvoiceColumnConfiguration>? activeColumns = null)
    {
        // 1. Columns
        var visibleColumns = GetVisibleColumns(activeColumns);

        // 2. Paginate
        var pages = _paginator.Paginate(
            invoice,
            GetRowsPerPage()
        );

        var qrPayload = BuildQrPayload(invoice);

        var qrCodeSvg = _qrCodeService.GenerateSvg(qrPayload);

        // 3. Render every page
        var html = new StringBuilder();

        foreach (var page in pages)
        {
            var model = BuildTemplateModel(
                invoice,
                page,
                visibleColumns,
                qrCodeSvg
            );

            var pageHtml = await RenderTemplateAsync(
                templateHtml,
                model
            );

            html.Append(pageHtml);
        }

        return html.ToString();
    }

    protected virtual async Task<string> RenderTemplateAsync(
        string templateHtml,
        InvoiceTemplateModel model)
    {
        return await _razor.CompileRenderStringAsync(
            $"invoice_{model.Invoice.Id}",
            templateHtml,
            model
        );
    }

    protected virtual InvoiceTemplateModel BuildTemplateModel(
        InvoiceNew invoice,
        InvoicePage page,
        List<InvoiceColumnConfiguration> columns,
        string qrCodeSvg)
    {
        return new InvoiceTemplateModel
        {
            Seller = BuildSeller(invoice),
            Buyer = BuildBuyer(invoice),
            Invoice = BuildInvoice(invoice),

            Page = BuildPage(
                invoice,
                page
            ),

            Columns = columns,
            QrCodeSvg = qrCodeSvg
        };
    }

    protected virtual SellerTemplateModel BuildSeller(
        InvoiceNew invoice)
    {
        return new SellerTemplateModel
        {
            Name = invoice.seller?.seller_name ?? string.Empty,
            Address = invoice.seller?.seller_address ?? string.Empty,
            City = invoice.seller?.seller_city ?? string.Empty,
            Mobile = FormatPhoneNumbers(
                invoice.seller?.seller_mobile
            ),
            Phone = invoice.seller?.seller_phone ?? string.Empty,
            GST = invoice.seller?.seller_gst_number ?? string.Empty,
            DrugLicense = FormatPhoneNumbers(
                invoice.seller?.seller_drug_licenses
            )
        };
    }

    protected virtual BuyerTemplateModel BuildBuyer(
        InvoiceNew invoice)
    {
        return new BuyerTemplateModel
        {
            Name = invoice.buyer?.buyer_name ?? string.Empty,
            Address = invoice.buyer?.buyer_address ?? string.Empty,
            City = invoice.buyer?.buyer_city ?? string.Empty,
            Mobile = FormatPhoneNumbers(
                invoice.buyer?.buyer_mobile
            ),
            GST = invoice.buyer?.buyer_gst_number ?? string.Empty,
            DrugLicense = invoice.buyer?.buyer_drug_license ?? string.Empty,
            MRName = invoice.buyer?.mr_name ?? string.Empty
        };
    }

    protected virtual InvoiceTemplateInfo BuildInvoice(
        InvoiceNew invoice)
    {
        return new InvoiceTemplateInfo
        {
            Id = invoice.invoice_id,
            Number = invoice.invoice_number ?? "N/A",
            Date = invoice.invoice_date.ToString("dd-MM-yyyy"),
            Type = invoice.invoice_type ?? "GST INVOICE",
            Remarks = invoice.remarks ?? string.Empty,
            PartyBalance = invoice.party_balance ?? 0m
        };
    }

    protected virtual InvoicePageTemplateModel BuildPage(
     InvoiceNew invoice,
     InvoicePage page)
    {
        var items = page.Items?
            .Select(BuildItem)
            .ToList()
            ?? new List<InvoiceItemTemplateModel>();

        return new InvoicePageTemplateModel
        {
            Number = page.PageNumber,
            TotalPages = page.TotalPages,

            IsFirstPage = page.IsFirstPage,
            IsLastPage = page.IsLastPage,

            Items = items,

            Summary = page.IsLastPage
                ? BuildSummary(invoice)
                : null,

            Terms = page.IsLastPage
                ? invoice.terms_and_conditions ?? []
                : [],

            ContinuationText = page.IsLastPage
                ? string.Empty
                : $"Continue Page No.... {page.PageNumber + 1}",

            // IMPORTANT
            BroughtForward = page.BroughtForward,
            CarriedForward = page.CarriedForward
        };
    }
    protected virtual InvoiceItemTemplateModel BuildItem(
        Item item)
    {
        return new InvoiceItemTemplateModel
        {
            Line = item.line,
            ProductName = FormatProductName(item),
            Quantity = item.quantity,
            FreeQuantity = item.free_quantity,
            Packing = item.packing,
            BatchNumber = item.batch_number,
            Expiry = item.expiry,
            HsnCode = item.hsn_code,
            Mrp = item.mrp,
            UnitPrice = item.unit_price,
            Discount = item.discount,
            TaxableAmount = item.taxable_value,

            CgstPercent =
                item.gst?.cgst_percent ?? 0m,

            SgstPercent =
                item.gst?.sgst_percent ?? 0m,

            GstFormatted = FormatGst(item),

            //Amount = CalculateAmount(item)
        };
    }

    protected virtual InvoiceSummaryTemplateModel?
        BuildSummary(InvoiceNew invoice)
    {
        if (invoice.summary == null)
            return null;

        return new InvoiceSummaryTemplateModel
        {
            TotalItemCount =
                invoice.summary.total_item_count ?? "0",

            SubTotal =
                invoice.summary.sub_total,

            CashDiscount =
                invoice.summary.cash_discount,

            TaxableAmount =
                invoice.summary.taxable_amount,

            Cgst =
                invoice.summary.cgst,

            Sgst =
                invoice.summary.sgst,

            NetPayable =
                invoice.summary.net_payable,

            AmountInWords =
                invoice.summary.amount_in_words ?? string.Empty
        };
    }

    //protected virtual decimal CalculateAmount(Item item)
    //{
    //    return
    //        (item.unit_price * item.quantity)
    //        - item.discount;
    //}

    protected virtual int GetRowsPerPage()
    {
        return 18;
    }

    protected abstract List<InvoiceColumnConfiguration>
        GetDefaultColumns();

    protected abstract string FormatProductName(Item item);

    protected virtual string FormatGst(Item item)
    {
        if (item.gst == null)
            return "0.0+0.0";

        return
            $"{item.gst.cgst_percent:F1}+" +
            $"{item.gst.sgst_percent:F1}";
    }

    protected List<InvoiceColumnConfiguration>
        GetVisibleColumns(
            List<InvoiceColumnConfiguration>? activeColumns)
    {
        var visible = activeColumns?
            .Where(c => c.is_visible)
            .OrderBy(c => c.display_order)
            .ToList();

        return visible is { Count: > 0 }
            ? visible
            : GetDefaultColumns();
    }

    protected string FormatPhoneNumbers(
        List<string>? numbers)
    {
        if (numbers == null || numbers.Count == 0)
            return string.Empty;

        return string.Join(" / ", numbers);
    }

    protected virtual string BuildQrPayload(InvoiceNew invoice)
    {
        return JsonSerializer.Serialize(new
        {
            invoice_id = invoice.invoice_id,
            invoice_number = invoice.invoice_number,
            invoice_date = invoice.invoice_date,
            seller_gst = invoice.seller?.seller_gst_number ?? string.Empty,
            buyer_gst = invoice.buyer?.buyer_gst_number ?? string.Empty,
            amount = invoice.summary?.net_payable ?? 0m
        });
    }
}