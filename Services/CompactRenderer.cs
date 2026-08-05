using server.Models;

namespace server.Services.Renderers;

public class CompactInvoiceRenderer : BaseInvoiceRenderer
{
    public CompactInvoiceRenderer(IWebHostEnvironment env) : base(env) { }

    protected override List<InvoiceColumnConfiguration> GetDefaultColumns()
    {
        return new List<InvoiceColumnConfiguration>
        {
            new() { column_key = "line", column_name = "#", display_order = 1, is_visible = true },
            new() { column_key = "product_name", column_name = "Item Description", display_order = 2, is_visible = true },
            new() { column_key = "quantity", column_name = "Qty", display_order = 3, is_visible = true },
            new() { column_key = "unit_price", column_name = "Rate", display_order = 4, is_visible = true },
            new() { column_key = "taxable_value", column_name = "Amount", display_order = 5, is_visible = true }
        };
    }

    protected override string GetAlignmentClass(string key, bool isHeader = false)
    {
        if (key.Equals("line", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("quantity", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("packing", StringComparison.OrdinalIgnoreCase))
        {
            return " class=\"text-center\"";
        }
        if (key.Equals("unit_price", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("taxable_value", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("mrp", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("discount", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("amount", StringComparison.OrdinalIgnoreCase))
        {
            return " class=\"text-right\"";
        }
        return " class=\"text-left\"";
    }

    protected override string FormatProductName(Item item)
    {
        var name = System.Net.WebUtility.HtmlEncode(item.product_name ?? string.Empty);
        var hsn = System.Net.WebUtility.HtmlEncode(item.hsn_code ?? string.Empty);
        var batch = System.Net.WebUtility.HtmlEncode(item.batch_number ?? string.Empty);
        var expiry = System.Net.WebUtility.HtmlEncode(item.expiry ?? string.Empty);

        var metaList = new List<string>();
        if (!string.IsNullOrWhiteSpace(hsn)) metaList.Add($"HSN: {hsn}");
        if (!string.IsNullOrWhiteSpace(batch)) metaList.Add($"B: {batch}");
        if (!string.IsNullOrWhiteSpace(expiry)) metaList.Add($"Exp: {expiry}");

        var metaHtml = metaList.Count > 0
            ? $"<br><small class=\"text-muted\">{string.Join(" | ", metaList)}</small>"
            : string.Empty;

        return $"<span class=\"fw-bold\">{name}</span>{metaHtml}";
    }

    protected override string FormatGst(Item item)
    {
        if (item.gst == null) return "0.0%";
        return $"{(item.gst.cgst_percent + item.gst.sgst_percent):F1}%";
    }
}