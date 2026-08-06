// server/Services/BaseInvoiceRenderer.cs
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
            // 1. Get visible columns
            var visibleColumns = GetVisibleColumns(activeColumns);

            // 2. Build common placeholders (Seller, Buyer, Invoice - never change)
            var commonPlaceholders = BuildCommonPlaceholders(invoice);

            // 3. Paginate items
            var pages = _paginator.Paginate(invoice, GetRowsPerPage());

            // 4. Generate HTML for each page
            var allPagesHtml = new StringBuilder();

            foreach (var page in pages)
            {
                var pageHtml = RenderPage(
                    page,
                    templateHtml,
                    visibleColumns,
                    commonPlaceholders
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

    /// <summary>
    /// Build placeholders that are common across ALL pages (Seller, Buyer, Invoice details)
    /// These never change between pages
    /// </summary>
    protected virtual Dictionary<string, string> BuildCommonPlaceholders(InvoiceNew invoice)
    {
        return new Dictionary<string, string>
        {
            // Seller
            ["{{SellerName}}"] = invoice.seller?.seller_name ?? string.Empty,
            ["{{SellerAddress}}"] = invoice.seller?.seller_address ?? string.Empty,
            ["{{SellerCity}}"] = invoice.seller?.seller_city ?? string.Empty,
            ["{{SellerMobile}}"] = FormatPhoneNumbers(invoice.seller?.seller_mobile),
            ["{{SellerPhone}}"] = invoice.seller?.seller_phone ?? string.Empty,
            ["{{SellerGST}}"] = invoice.seller?.seller_gst_number ?? string.Empty,
            ["{{SellerDrugLicense}}"] = FormatPhoneNumbers(invoice.seller?.seller_drug_licenses),

            // Buyer
            ["{{BuyerName}}"] = invoice.buyer?.buyer_name ?? string.Empty,
            ["{{BuyerAddress}}"] = invoice.buyer?.buyer_address ?? string.Empty,
            ["{{BuyerCity}}"] = invoice.buyer?.buyer_city ?? string.Empty,
            ["{{BuyerPhone}}"] = FormatPhoneNumbers(invoice.buyer?.buyer_mobile),
            ["{{BuyerGST}}"] = invoice.buyer?.buyer_gst_number ?? string.Empty,
            ["{{BuyerDrugLicense}}"] = invoice.buyer?.buyer_drug_license ?? string.Empty,
            ["{{MRName}}"] = invoice.buyer?.mr_name ?? string.Empty,

            // Invoice
            ["{{InvoiceNumber}}"] = invoice.invoice_number ?? "N/A",
            ["{{InvoiceDate}}"] = invoice.invoice_date.ToString("dd-MM-yyyy"),
            ["{{InvoiceType}}"] = invoice.invoice_type ?? "GST INVOICE",
        };
    }

    /// <summary>
    /// Build placeholders that are specific to a page (Items, Page Number, Summary)
    /// These change for every page
    /// </summary>
    protected virtual Dictionary<string, string> BuildPagePlaceholders(
        InvoicePage page,
        string tableHeaderHtml,
        string itemsHtml,
        string termsHtml)
    {
        var invoice = page.Header;
        var continuationText = page.IsLastPage ? "" : "Continued...";
        var pageIndicator = $"Page {page.PageNumber} of {page.TotalPages}";
        var showSummary = page.IsLastPage ? "block" : "none";

        return new Dictionary<string, string>
        {
            // Page Info
            ["{{PageNumber}}"] = page.PageNumber.ToString(),
            ["{{TotalPages}}"] = page.TotalPages.ToString(),
            ["{{PageIndicator}}"] = pageIndicator,
            ["{{ContinuationText}}"] = continuationText,

            // Table
            ["{{TableHeader}}"] = tableHeaderHtml,
            ["{{Items}}"] = itemsHtml,

            // Summary - Only on last page
            ["{{ShowSummary}}"] = showSummary,
            ["{{AmountInWords}}"] = page.IsLastPage ? (invoice.summary?.amount_in_words ?? string.Empty) : string.Empty,
            ["{{SubTotal}}"] = page.IsLastPage ? (invoice.summary?.sub_total.ToString("F2") ?? "0.00") : string.Empty,
            ["{{TotalItemQty}}"] = page.IsLastPage ? (invoice.summary?.total_item_count ?? "0") : string.Empty,
            ["{{CashDiscount}}"] = page.IsLastPage ? (invoice.summary?.cash_discount.ToString("F2") ?? "0.00") : string.Empty,
            ["{{Remarks}}"] = page.IsLastPage ? (invoice.remarks ?? string.Empty) : string.Empty,
            ["{{TaxableAmount}}"] = page.IsLastPage ? (invoice.summary?.taxable_amount.ToString("F2") ?? "0.00") : string.Empty,
            ["{{SGST}}"] = page.IsLastPage ? (invoice.summary?.sgst.ToString("F2") ?? "0.00") : string.Empty,
            ["{{CGST}}"] = page.IsLastPage ? (invoice.summary?.cgst.ToString("F2") ?? "0.00") : string.Empty,
            ["{{PartyBalance}}"] = page.IsLastPage ? (invoice.party_balance?.ToString("F2") ?? "0.00") : string.Empty,
            ["{{NetPayable}}"] = page.IsLastPage ? (invoice.summary?.net_payable.ToString("F2") ?? "0.00") : string.Empty,

            // Terms - Only on last page
            ["{{TermsSection}}"] = page.IsLastPage ? termsHtml : string.Empty,
        };
    }

    protected virtual string RenderPage(
        InvoicePage page,
        string templateHtml,
        List<InvoiceColumnConfiguration> visibleColumns,
        Dictionary<string, string> commonPlaceholders)
    {
        // Generate page-specific HTML
        var tableHeaderHtml = GenerateTableHeaderHtml(visibleColumns);
        var itemsHtml = GenerateItemsHtml(page.Items, visibleColumns);
        var termsHtml = GenerateTermsHtml(page.Header.terms_and_conditions);

        // Build page-specific placeholders
        var pagePlaceholders = BuildPagePlaceholders(
            page,
            tableHeaderHtml,
            itemsHtml,
            termsHtml
        );

        // Apply all placeholders
        var pageHtml = templateHtml;

        // Apply common placeholders (Seller, Buyer, Invoice)
        foreach (var kvp in commonPlaceholders)
        {
            pageHtml = pageHtml.Replace(kvp.Key, kvp.Value);
        }

        // Apply page-specific placeholders (Items, Page Number, Summary)
        foreach (var kvp in pagePlaceholders)
        {
            pageHtml = pageHtml.Replace(kvp.Key, kvp.Value);
        }

        return pageHtml;
    }

    protected virtual int GetRowsPerPage()
    {
        return 18; // Default for A4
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
        sb.AppendLine("<tr class=\"item-head\">");
        foreach (var col in columns)
        {
            var alignClass = GetAlignmentClass(col.column_key, true);
            sb.AppendLine($"    <th{alignClass}>{System.Net.WebUtility.HtmlEncode(col.column_name)}</th>");
        }
        sb.AppendLine("</tr>");
        return sb.ToString();
    }

    // In BaseInvoiceRenderer.cs
    protected virtual string GenerateItemsHtml(List<Item>? items, List<InvoiceColumnConfiguration> columns)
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

    protected string FormatPhoneNumbers(List<string>? numbers)
    {
        if (numbers == null || numbers.Count == 0) return string.Empty;
        return string.Join(" / ", numbers);
    }
}