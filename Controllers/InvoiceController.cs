using Microsoft.AspNetCore.Mvc;
using Microsoft.Playwright;
using server.Models;
using server.Services;
using System.Text.Json;

namespace server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoiceController : ControllerBase
{
    private readonly MasterService _masterService;
    private readonly InvoiceRendererFactory _rendererFactory;

    public InvoiceController(MasterService masterService, InvoiceRendererFactory rendererFactory)
    {
        _masterService = masterService;
        _rendererFactory = rendererFactory;
    }

    [HttpGet("{invoiceType}/{userId:int}")]
    public async Task<IActionResult> DownloadInvoiceNew(string invoiceType, int userId)
    {
        var userInvoice = _masterService.GetUserInvoices()
            .FirstOrDefault(x => x.user_id == userId);

        if (userInvoice == null)
            return NotFound(new { message = "No invoice assigned." });

        var invoice = _masterService.GetInvoicesNew()
            .FirstOrDefault(x => x.invoice_id == userInvoice.invoice_id);
        Console.WriteLine(JsonSerializer.Serialize(invoice));

        if (invoice == null)
            return NotFound(new { message = "Invoice not found." });

        var userTemplate = _masterService.GetUserTemplates()
            .FirstOrDefault(x => x.user_id == userId)
            ?? new UserSelectTemplate { user_id = userId, template_id = 1 };


        var template = _masterService.GetTemplates()
            .FirstOrDefault(x => x.templete_id == userTemplate.template_id);

        if (template == null)
            return NotFound(new { message = "Template not found." });

        // 1. Fetch active, ordered columns for this user
        var activeColumns = _masterService.GetActiveUserColumns(userId);

        var templateHtml = await System.IO.File.ReadAllTextAsync(template.html_path);
         
        var renderer = _rendererFactory.GetRenderer(invoiceType);
        
        // Render entire invoice into single contiguous HTML (no manual page slicing)
        var fullHtml = renderer.Render(invoice, templateHtml, activeColumns);

        PdfOptions pdfOptions = invoiceType.ToLower() switch
        {
            // Standard A4 Invoice
            "a4" => new PdfOptions
            {
                Format = "A4",
                DisplayHeaderFooter = true,

                HeaderTemplate = "<div></div>",

                FooterTemplate =
                @"<div style='width:100%;
                     font-size:9px;
                     color:#555;
                     padding:0 10mm;
                     text-align:right;'>
                Page <span class='pageNumber'></span> of
                <span class='totalPages'></span>
                </div>",
                Margin = new Margin
                {
                    Top = "4mm",
                    Bottom = "10mm",
                    Left = "10mm",
                    Right = "10mm"
                }
            },
            //Compact Half of A4 height
            "compact" => new PdfOptions
            {
                Width = "210mm",
                Height = "148.5mm",
                DisplayHeaderFooter = true,

                HeaderTemplate = "<div></div>",

                FooterTemplate =
                @"<div style='width:100%;
                     font-size:9px;
                     color:#555;
                     padding:0 10mm;
                     text-align:right;'>
                Page <span class='pageNumber'></span> of
                <span class='totalPages'></span>
                </div>",
                Margin = new Margin
                {
                    Top = "4mm",
                    Bottom = "10mm",
                    Left = "5mm",
                    Right = "5mm"
                }
            },
            // 80mm Thermal Receipt
            "thermal" => new PdfOptions
            {
                Width = "80mm",
                AutoHeight = true,
                Margin = new Margin
                {
                    Top = "0mm",
                    Bottom = "0mm",
                    Left = "0mm",
                    Right = "0mm"
                }
            },
            // Default
            _ => throw new ArgumentException($"Unsupported invoice type '{invoiceType}'.")
        };

        // Generate PDF directly via Playwright
        var pdfBytes = await PdfGenerator.GenerateAsync(fullHtml , pdfOptions);
        var fileName = invoice.invoice_number.Replace("/", "-");

        return File(pdfBytes, "application/pdf", $"{fileName}.pdf");
    }
}