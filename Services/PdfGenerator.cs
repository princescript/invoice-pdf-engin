using Microsoft.Playwright;
namespace server.Services;

public class PdfGenerator
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;
    private static readonly SemaphoreSlim Semaphore = new(1, 1);

    private static async Task<IBrowser> GetBrowserAsync()
    {
        if (_browser != null && _browser.IsConnected)
            return _browser;

        await Semaphore.WaitAsync();
        try
        {
            if (_browser == null || !_browser.IsConnected)
            {
                _playwright ??= await Playwright.CreateAsync();

                _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = true,
                    Args = new[]
                    {
                        "--no-sandbox",
                        "--disable-setuid-sandbox",
                        "--disable-dev-shm-usage"
                    }
                });
            }

            return _browser;
        }
        finally
        {
            Semaphore.Release();
        }
    }

    public static async Task<byte[]> GenerateAsync(string html, PdfOptions options)
    {
        var browser = await GetBrowserAsync();

        await using var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        try
        {
            await page.SetContentAsync(html, new PageSetContentOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle,
                Timeout = 30000
            });

            await page.EvaluateAsync("document.fonts.ready");

            var pdfOptions = new PagePdfOptions
            {
                PrintBackground = options.PrintBackground,
                Margin = options.Margin,

                // NEW
                DisplayHeaderFooter = options.DisplayHeaderFooter,
                HeaderTemplate = options.HeaderTemplate,
                FooterTemplate = options.FooterTemplate
            };

            // Standard paper sizes (A4, Letter...)
            if (!string.IsNullOrWhiteSpace(options.Format))
            {
                pdfOptions.Format = options.Format;
            }

            // Custom width
            if (!string.IsNullOrWhiteSpace(options.Width))
            {
                pdfOptions.Width = options.Width;
            }

            // Auto height (Thermal)
            if (options.AutoHeight)
            {
                var height = await page.EvaluateAsync<int>(@"
                () => {
                    const invoice =
                        document.querySelector('.invoice') ??
                        document.querySelector('.invoice-master') ??
                        document.body;

                    return Math.ceil(invoice.scrollHeight);
                }");

                pdfOptions.Height = $"{height + 2}px";
            }
            // Fixed custom height
            else if (!string.IsNullOrWhiteSpace(options.Height))
            {
                pdfOptions.Height = options.Height;
            }

            return await page.PdfAsync(pdfOptions);
        }
        finally
        {
            await page.CloseAsync();
        }
    }
}

public class PdfOptions
{
    /// <summary>
    /// A4, A5, Letter, Legal...
    /// Leave null for custom paper.
    /// </summary>
    public string? Format { get; set; }

    /// <summary>
    /// Custom width (80mm, 100mm...)
    /// </summary>
    public string? Width { get; set; }

    /// <summary>
    /// Fixed custom height.
    /// Ignored when AutoHeight = true.
    /// </summary>
    public string? Height { get; set; }

    /// <summary>
    /// Automatically measure HTML height.
    /// Intended for thermal receipts.
    /// </summary>
    public bool AutoHeight { get; set; }

    public bool PrintBackground { get; set; } = true;

    public Margin Margin { get; set; } = new();

    public bool DisplayHeaderFooter { get; set; }

    public string? HeaderTemplate { get; set; }

    public string? FooterTemplate { get; set; }
}

