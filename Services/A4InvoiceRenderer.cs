// server/Services/Renderers/A4InvoiceRenderer.cs
using server.Models;
using System.Text;

namespace server.Services.Renderers;

public class A4InvoiceRenderer : BaseInvoiceRenderer
{
    public A4InvoiceRenderer(IWebHostEnvironment env) : base(env) { }

    protected override int GetRowsPerPage()
    { 
        return 32; // 32 is the right rows per A4 page for now 
    }

    protected override List<InvoiceColumnConfiguration> GetDefaultColumns()
    {
        return new List<InvoiceColumnConfiguration>
        {
            new() { column_key = "line", column_name = "S.No", display_order = 1, is_visible = true },
            new() { column_key = "product_name", column_name = "Product", display_order = 2, is_visible = true },
            new() { column_key = "quantity", column_name = "Qty", display_order = 3, is_visible = true },
            new() { column_key = "free_quantity", column_name = "Free", display_order = 4, is_visible = true },
            new() { column_key = "packing", column_name = "Pack", display_order = 5, is_visible = true },
            new() { column_key = "batch_number", column_name = "Batch", display_order = 6, is_visible = true },
            new() { column_key = "expiry", column_name = "Exp", display_order = 7, is_visible = true },
            new() { column_key = "mrp", column_name = "MRP", display_order = 8, is_visible = true },
            new() { column_key = "hsn_code", column_name = "HSN", display_order = 9, is_visible = true },
            new() { column_key = "unit_price", column_name = "Rate", display_order = 10, is_visible = true },
            new() { column_key = "taxable_value", column_name = "Value", display_order = 11, is_visible = true },
            new() { column_key = "discount", column_name = "Disc%", display_order = 12, is_visible = true },
            new() { column_key = "gst", column_name = "GST", display_order = 13, is_visible = true }
        };
    }

    protected override string GetAlignmentClass(string key, bool isHeader = false)
    {
        if (key.Equals("line", StringComparison.OrdinalIgnoreCase))
        {
            return " class=\"text-center\"";
        }
        if (key.Equals("quantity", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("free_quantity", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("packing", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("batch_number", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("expiry", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("hsn_code", StringComparison.OrdinalIgnoreCase))
        {
            return " class=\"text-center\"";
        }
        if (key.Equals("mrp", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("unit_price", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("taxable_value", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("discount", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("gst", StringComparison.OrdinalIgnoreCase))
        {
            return " class=\"text-right\"";
        }
        return " class=\"text-left\"";
    }

    protected override string FormatProductName(Item item)
    {
        var name = System.Net.WebUtility.HtmlEncode(item.product_name ?? string.Empty);
        return name;
    }

    protected override string FormatGst(Item item)
    {
        if (item.gst == null) return "0.0+0.0";
        return $"{item.gst.cgst_percent:F1}+{item.gst.sgst_percent:F1}";
    }

    // ==================== ADD THIS OVERRIDE ====================
    protected override string GenerateItemsHtml(List<Item>? items, List<InvoiceColumnConfiguration> columns)
    {
        if (items == null || items.Count == 0) return string.Empty;

        // Define which columns should be bold (S.No, Product, Qty, Free, MRP, Rate)
        var boldColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "line",          // S.No
            "product_name",  // Product
            "quantity",      // Qty
            "free_quantity", // Free
            "mrp",           // MRP
            "unit_price"     // Rate
        };

        var sb = new StringBuilder();
        foreach (var item in items)
        {
            sb.AppendLine("<tr>");
            foreach (var col in columns)
            {
                var cellValue = GetPropertyValue(item, col.column_key);
                var alignClass = GetAlignmentClass(col.column_key);

                // Check if this column should be bold
                if (boldColumns.Contains(col.column_key))
                {
                    // Extract class name from alignClass
                    var classAttr = alignClass.Replace("class=\"", "").Replace("\"", "");
                    if (!string.IsNullOrEmpty(classAttr))
                    {
                        // Add bold class to existing classes
                        sb.AppendLine($"    <td class=\"{classAttr.Trim()} bold-cell\">{cellValue}</td>");
                    }
                    else
                    {
                        // If no alignment class, just add bold class
                        sb.AppendLine($"    <td class=\"bold-cell\">{cellValue}</td>");
                    }
                }
                else
                {
                    // Regular cell without bold
                    sb.AppendLine($"    <td{alignClass}>{cellValue}</td>");
                }
            }
            sb.AppendLine("</tr>");
        }
        return sb.ToString();
    }
}