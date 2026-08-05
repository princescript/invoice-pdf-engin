using server.Models;
using System.Text;

namespace server.Services.Renderers;

public class Thermal80mmRenderer : BaseInvoiceRenderer
{
    public Thermal80mmRenderer(IWebHostEnvironment env) : base(env) { }

    protected override List<InvoiceColumnConfiguration> GetDefaultColumns()
    {
        return new List<InvoiceColumnConfiguration>
        {
            new() { column_key = "line", column_name = "#", display_order = 1, is_visible = true },
            new() { column_key = "product_name", column_name = "Item", display_order = 2, is_visible = true },
            new() { column_key = "quantity", column_name = "Qty", display_order = 3, is_visible = true },
            new() { column_key = "unit_price", column_name = "Rate", display_order = 4, is_visible = true },
            new() { column_key = "taxable_value", column_name = "Amount", display_order = 5, is_visible = true }
        };
    }

    protected override string GetAlignmentClass(string key, bool isHeader = false)
    {
        if (key.Equals("line", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("quantity", StringComparison.OrdinalIgnoreCase))
        {
            return " class=\"center\"";
        }
        if (key.Equals("unit_price", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("taxable_value", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("mrp", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("discount", StringComparison.OrdinalIgnoreCase))
        {
            return " class=\"right\"";
        }
        return string.Empty;
    }

    protected override string FormatProductName(Item item)
    {
        var name = System.Net.WebUtility.HtmlEncode(item.product_name ?? string.Empty);
        var batch = System.Net.WebUtility.HtmlEncode(item.batch_number ?? string.Empty);
        var expiry = System.Net.WebUtility.HtmlEncode(item.expiry ?? string.Empty);
        var packing = System.Net.WebUtility.HtmlEncode(item.packing ?? string.Empty);

        var details = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(batch)) details.Append(batch);
        if (!string.IsNullOrWhiteSpace(expiry))
        {
            if (details.Length > 0) details.Append("  |  ");
            details.Append(expiry);
        }

        var detailHtml = details.Length > 0
            ? $"<div class=\"product-detail\">{details}</div>"
            : string.Empty;

        return $"<div class=\"product-name\">{name}<span class=\"packing\"> ({packing})</span></div>{detailHtml}";
    }
}