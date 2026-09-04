using RazorLight;
using server.Models;

namespace server.Services.Renderers;

public sealed class CompactInvoiceRenderer : BaseInvoiceRenderer
{
    public CompactInvoiceRenderer(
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
        return 16;
    }

    protected override List<InvoiceColumnConfiguration> GetDefaultColumns()
    {
        return
        [
            new()
            {
                column_key = "line",
                column_name = "S.No",
                display_order = 1,
                is_visible = true
            },
            new()
            {
                column_key = "product_name",
                column_name = "Product Name",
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
                column_key = "free_quantity",
                column_name = "Free",
                display_order = 4,
                is_visible = true
            },
            new()
            {
                column_key = "packing",
                column_name = "Packing",
                display_order = 5,
                is_visible = true
            },
            new()
            {
                column_key = "batch_number",
                column_name = "Batch",
                display_order = 6,
                is_visible = true
            },
            new()
            {
                column_key = "expiry",
                column_name = "Exp",
                display_order = 7,
                is_visible = true
            },
            new()
            {
                column_key = "mrp",
                column_name = "MRP",
                display_order = 8,
                is_visible = true
            },
            new()
            {
                column_key = "hsn_code",
                column_name = "HSN",
                display_order = 9,
                is_visible = true
            },
            new()
            {
                column_key = "unit_price",
                column_name = "Price",
                display_order = 10,
                is_visible = true
            },
           new()
            {
               column_key = "taxable_amount",   // FIX
               column_name = "Value",
                display_order = 11,
                is_visible = true
            },
            new()
            {
                column_key = "discount",
                column_name = "Disc%",
                display_order = 12,
                is_visible = true
            },
            new()
            {
                column_key = "gst",
                column_name = "GST",
                display_order = 13,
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
