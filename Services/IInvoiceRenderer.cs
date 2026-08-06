// server/Services/BaseInvoiceRenderer.cs (Modified)
using server.Models;
using System.Reflection;
using System.Text;

namespace server.Services;

public interface IInvoiceRenderer
{
    string Render(
        InvoiceNew invoice,
        string templateHtml,
        List<InvoiceColumnConfiguration>? columns);
}

public abstract class BaseInvoiceRenderer : IInvoiceRenderer
{
    protected readonly IWebHostEnvironment _env;
    protected readonly PropertyInfo[] _itemProperties;
    protected readonly InvoicePaginator _paginator;

    protected BaseInvoiceRenderer(IWebHostEnvironment env)
    {
        _env = env;
        _paginator = new InvoicePaginator();
        _itemProperties = typeof(Item).GetProperties(BindingFlags.Public | BindingFlags.Instance);
    }

    public virtual string Render(
        InvoiceNew invoice,
        string templateHtml,
        List<InvoiceColumnConfiguration>? activeColumns = null)
    {
        try
        {
            // Paginate the invoice
            var pages = _paginator.Paginate(invoice, GetRowsPerPage());

            // Generate HTML for each page
            var allPagesHtml = new StringBuilder();

            foreach (var page in pages)
            {
                var pageHtml = RenderPage(
                    page,
                    templateHtml,
                    activeColumns
                );
                allPagesHtml.Append(pageHtml);
            }

            return allPagesHtml.ToString();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error rendering invoice: {ex.Message}");
            return templateHtml;
        }
    }

    protected virtual int GetRowsPerPage()
    {
        // Default 18 rows per page for A4
        // Override in derived classes for different sizes
        return 18;
    }

    protected virtual string RenderPage(
        InvoicePage page,
        string templateHtml,
        List<InvoiceColumnConfiguration>? activeColumns = null)
    {
        var visibleColumns = GetVisibleColumns(activeColumns);
        var tableHeaderHtml = GenerateTableHeaderHtml(visibleColumns);
        var itemsHtml = GenerateItemsHtml(page.Items, visibleColumns);
        var termsHtml = GenerateTermsHtml(page.Header.terms_and_conditions);

        // Apply placeholders with page context
        return ApplyPagePlaceholders(
            page,
            templateHtml,
            tableHeaderHtml,
            itemsHtml,
            termsHtml);
    }

    protected abstract List<InvoiceColumnConfiguration> GetDefaultColumns();
    protected abstract string GetAlignmentClass(string key, bool isHeader = false);
    protected abstract string FormatProductName(Item item);

    protected virtual string FormatGst(Item item)
    {
        if (item.gst == null) return "0.0+0.0";
        return $"{item.gst.cgst_percent:F1}+{item.gst.sgst_percent:F1}";
    }

    protected List<InvoiceColumnConfiguration> GetVisibleColumns(List<InvoiceColumnConfiguration>? activeColumns)
    {
        var visible = activeColumns?.Where(c => c.is_visible).OrderBy(c => c.display_order).ToList();
        return (visible == null || visible.Count == 0) ? GetDefaultColumns() : visible;
    }

    protected string GenerateTableHeaderHtml(List<InvoiceColumnConfiguration> columns)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<tr>");
        foreach (var col in columns)
        {
            var alignClass = GetAlignmentClass(col.column_key, true);
            sb.AppendLine($"    <th{alignClass}>{System.Net.WebUtility.HtmlEncode(col.column_name)}</th>");
        }
        sb.AppendLine("</tr>");
        return sb.ToString();
    }

    protected string GenerateItemsHtml(List<Item>? items, List<InvoiceColumnConfiguration> columns)
    {
        if (items == null || items.Count == 0) return string.Empty;

        var sb = new StringBuilder();
        foreach (var item in items)
        {
            sb.AppendLine("<tr>");
            foreach (var col in columns)
            {
                var cellValue = GetPropertyValue(item, col.column_key);
                var alignClass = GetAlignmentClass(col.column_key);
                sb.AppendLine($"    <td{alignClass}>{cellValue}</td>");
            }
            sb.AppendLine("</tr>");
        }
        return sb.ToString();
    }

    protected string GetPropertyValue(Item item, string key)
    {
        if (key.Equals("product_name", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("item", StringComparison.OrdinalIgnoreCase))
        {
            return FormatProductName(item);
        }

        if (key.Equals("gst", StringComparison.OrdinalIgnoreCase))
        {
            return FormatGst(item);
        }

        var prop = _itemProperties.FirstOrDefault(p =>
            p.Name.Equals(key, StringComparison.OrdinalIgnoreCase));

        if (prop == null) return string.Empty;

        var value = prop.GetValue(item);
        if (value == null) return string.Empty;

        return FormatValue(value, key);
    }

    protected virtual string FormatValue(object value, string key)
    {
        var isMonetary = IsMonetaryField(key);
        return value switch
        {
            decimal d => d.ToString(isMonetary ? "F2" : "F0"),
            double d => d.ToString(isMonetary ? "F2" : "F0"),
            float f => f.ToString(isMonetary ? "F2" : "F0"),
            int i => i.ToString(),
            long l => l.ToString(),
            DateTime dt => dt.ToString("dd-MM-yyyy"),
            _ => System.Net.WebUtility.HtmlEncode(value.ToString() ?? string.Empty)
        };
    }

    protected bool IsMonetaryField(string key)
    {
        return key.Equals("mrp", StringComparison.OrdinalIgnoreCase) ||
               key.Equals("unit_price", StringComparison.OrdinalIgnoreCase) ||
               key.Equals("taxable_value", StringComparison.OrdinalIgnoreCase) ||
               key.Equals("discount", StringComparison.OrdinalIgnoreCase) ||
               key.Equals("amount", StringComparison.OrdinalIgnoreCase);
    }

    protected string GenerateTermsHtml(List<string>? terms)
    {
        if (terms == null || terms.Count == 0) return string.Empty;

        var sb = new StringBuilder();
        for (int i = 0; i < terms.Count; i++)
        {
            sb.AppendLine($"<div class=\"term-item\">{i + 1}. {System.Net.WebUtility.HtmlEncode(terms[i])}</div>");
        }
        return sb.ToString();
    }

    protected string ApplyPagePlaceholders(
        InvoicePage page,
        string templateHtml,
        string tableHeaderHtml,
        string itemsHtml,
        string termsHtml)
    {
        var invoice = page.Header;

        // Add page number and continuation info
        var continuationText = page.IsLastPage ? "" : "Continued...";
        var pageIndicator = $"Page {page.PageNumber} of {page.TotalPages}";

        return templateHtml
            // Seller
            .Replace("{{SellerName}}", invoice.seller?.seller_name ?? string.Empty)
            .Replace("{{SellerAddress}}", invoice.seller?.seller_address ?? string.Empty)
            .Replace("{{SellerCity}}", invoice.seller?.seller_city ?? string.Empty)
            .Replace("{{SellerMobile}}", FormatPhoneNumbers(invoice.seller?.seller_mobile))
            .Replace("{{SellerPhone}}", invoice.seller?.seller_phone ?? string.Empty)
            .Replace("{{SellerGST}}", invoice.seller?.seller_gst_number ?? string.Empty)
            .Replace("{{SellerDrugLicense}}", FormatPhoneNumbers(invoice.seller?.seller_drug_licenses))

            // Buyer
            .Replace("{{BuyerName}}", invoice.buyer?.buyer_name ?? string.Empty)
            .Replace("{{BuyerAddress}}", invoice.buyer?.buyer_address ?? string.Empty)
            .Replace("{{BuyerCity}}", invoice.buyer?.buyer_city ?? string.Empty)
            .Replace("{{BuyerPhone}}", FormatPhoneNumbers(invoice.buyer?.buyer_mobile))
            .Replace("{{BuyerGST}}", invoice.buyer?.buyer_gst_number ?? string.Empty)
            .Replace("{{BuyerDrugLicense}}", invoice.buyer?.buyer_drug_license ?? string.Empty)
            .Replace("{{MRName}}", invoice.buyer?.mr_name ?? string.Empty)

            // Invoice
            .Replace("{{InvoiceNumber}}", invoice.invoice_number ?? "N/A")
            .Replace("{{InvoiceDate}}", invoice.invoice_date.ToString("dd-MM-yyyy"))
            .Replace("{{InvoiceType}}", invoice.invoice_type ?? "GST INVOICE")

            // Page Info
            .Replace("{{PageNumber}}", page.PageNumber.ToString())
            .Replace("{{TotalPages}}", page.TotalPages.ToString())
            .Replace("{{PageIndicator}}", pageIndicator)
            .Replace("{{ContinuationText}}", continuationText)

            // Table
            .Replace("{{TableHeader}}", tableHeaderHtml)
            .Replace("{{Items}}", itemsHtml)

            // Summary - Only on last page
            .Replace("{{AmountInWords}}", page.IsLastPage ? (invoice.summary?.amount_in_words ?? string.Empty) : string.Empty)
            .Replace("{{SubTotal}}", page.IsLastPage ? (invoice.summary?.sub_total.ToString("F2") ?? "0.00") : string.Empty)
            .Replace("{{TotalItemQty}}", page.IsLastPage ? (invoice.summary?.total_item_count ?? "0") : string.Empty)
            .Replace("{{CashDiscount}}", page.IsLastPage ? (invoice.summary?.cash_discount.ToString("F2") ?? "0.00") : string.Empty)
            .Replace("{{Remarks}}", page.IsLastPage ? (invoice.remarks ?? string.Empty) : string.Empty)
            .Replace("{{TaxableAmount}}", page.IsLastPage ? (invoice.summary?.taxable_amount.ToString("F2") ?? "0.00") : string.Empty)
            .Replace("{{SGST}}", page.IsLastPage ? (invoice.summary?.sgst.ToString("F2") ?? "0.00") : string.Empty)
            .Replace("{{CGST}}", page.IsLastPage ? (invoice.summary?.cgst.ToString("F2") ?? "0.00") : string.Empty)
            .Replace("{{PartyBalance}}", page.IsLastPage ? (invoice.party_balance?.ToString("F2") ?? "0.00") : string.Empty)
            .Replace("{{NetPayable}}", page.IsLastPage ? (invoice.summary?.net_payable.ToString("F2") ?? "0.00") : string.Empty)

            // Terms - Only on last page
            .Replace("{{TermsSection}}", page.IsLastPage ? termsHtml : string.Empty)

            // Show/Hide summary visibility
            .Replace("{{ShowSummary}}", page.IsLastPage ? "block" : "none");
    }

    protected string FormatPhoneNumbers(List<string>? numbers)
    {
        if (numbers == null || numbers.Count == 0) return string.Empty;
        return string.Join(" / ", numbers);
    }
}