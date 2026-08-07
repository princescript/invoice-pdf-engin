using server.Models;

namespace server.Services;

public class InvoicePaginator
{
    public List<InvoicePage> Paginate(
        InvoiceNew invoice,
        int rowsPerPage = 18)
    {
        if (rowsPerPage <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rowsPerPage),
                "Rows per page must be greater than zero.");
        }

        // --------------------------------------------------
        // 1. Sort items
        // --------------------------------------------------

        var sortedItems = invoice.items?
            .OrderBy(i => i.line)
            .ToList()
            ?? [];

        var totalItems = sortedItems.Count;

        // --------------------------------------------------
        // 2. Empty invoice
        // --------------------------------------------------

        if (totalItems == 0)
        {
            return
            [
                new InvoicePage
                {
                    PageNumber = 1,
                    TotalPages = 1,

                    Header = invoice,

                    Items = [],

                    IsFirstPage = true,
                    IsLastPage = true,

                    TotalItems = 0,

                    BroughtForward = 0m,
                    CarriedForward = 0m
                }
            ];
        }

        // --------------------------------------------------
        // 3. Calculate page count
        // --------------------------------------------------

        var totalPages = (int)Math.Ceiling(
            totalItems / (double)rowsPerPage
        );

        var pages = new List<InvoicePage>(totalPages);

        // --------------------------------------------------
        // 4. Create pages
        // --------------------------------------------------

        for (int pageIndex = 0; pageIndex < totalPages; pageIndex++)
        {
            var startIndex = pageIndex * rowsPerPage;

            var pageItems = sortedItems
                .Skip(startIndex)
                .Take(rowsPerPage)
                .ToList();

            pages.Add(
                new InvoicePage
                {
                    PageNumber = pageIndex + 1,
                    TotalPages = totalPages,

                    Header = invoice,

                    Items = pageItems,

                    IsFirstPage = pageIndex == 0,
                    IsLastPage = pageIndex == totalPages - 1,

                    TotalItems = totalItems
                });
        }

        // --------------------------------------------------
        // 5. Calculate B/F and C/F
        // --------------------------------------------------

        decimal runningTotal = 0m;

        foreach (var page in pages)
        {
            // ----------------------------------------------
            // B/F
            // ----------------------------------------------
            // Page 1 => 0
            // Page 2 => Page 1 cumulative total
            // Page 3 => Page 1 + Page 2 cumulative total
            // ----------------------------------------------

            page.BroughtForward = runningTotal;

            // ----------------------------------------------
            // Current page amount
            // ----------------------------------------------

            var currentPageTotal = page.Items.Sum(
                item => item.taxable_value
            );

            // ----------------------------------------------
            // Add current page
            // ----------------------------------------------

            runningTotal += currentPageTotal;

            // ----------------------------------------------
            // C/F
            // ----------------------------------------------

            page.CarriedForward = runningTotal;
        }

        return pages;
    }
}