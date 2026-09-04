using RazorLight;
using server.Models;

namespace server.Services.Renderers;

public sealed class Thermal80mmRenderer : BaseInvoiceRenderer
{
    public Thermal80mmRenderer(
         IWebHostEnvironment env,
         InvoicePaginator invoicePaginator,
         RazorLightEngine razor,
         IQrCodeService qrCodeService)
         : base(
             env,
             invoicePaginator,
             razor,
             qrCodeService)
    {
    }

    protected override int GetRowsPerPage()
    {
        return int.MaxValue;
    }

    protected override List<InvoiceColumnConfiguration> GetDefaultColumns()
    {
        return
        [
            new()
            {
                column_key = "line",
                column_name = "#",
                display_order = 1,
                is_visible = true
            },
            new()
            {
                column_key = "product_name",
                column_name = "Item",
                display_order = 2,
                is_visible = true
            },
            new()
            {
                column_key = "quantity",
                column_name = "Qty",
                display_order = 3,
                is_visible = true
            },
            new()
            {
                column_key = "unit_price",
                column_name = "Rate",
                display_order = 4,
                is_visible = true
            },
            new()
            {
                column_key = "taxable_amount",
                column_name = "Amount",
                display_order = 5,
                is_visible = true
            }
        ];
    }

    protected override string FormatProductName(Item item)
    {
        return item.product_name ?? string.Empty;
    }

    protected override string FormatGst(Item item)
    {
        if (item.gst == null)
            return "0.0+0.0";

        return $"{item.gst.cgst_percent:F1}+{item.gst.sgst_percent:F1}";
    }
}
