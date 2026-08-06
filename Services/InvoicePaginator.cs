using server.Models;

namespace server.Services;

public class InvoicePaginator
{
    public List<InvoicePage> Paginate(InvoiceNew invoice, int rowsPerPage = 18)
    {
        var pages = new List<InvoicePage>();

        // Sort items by line number
        var sortedItems = invoice.items?.OrderBy(i => i.line).ToList() ?? new List<Item>();
        var totalItems = sortedItems.Count;

        if (totalItems == 0)
        {
            // Handle empty invoice
            pages.Add(new InvoicePage
            {
                PageNumber = 1,
                TotalPages = 1,
                Header = invoice,
                Items = new List<Item>(),
                IsLastPage = true,
                IsFirstPage = true,
                TotalItems = 0
            });
            return pages;
        }

        // Calculate total pages
        var totalPages = (int)Math.Ceiling(totalItems / (double)rowsPerPage);

        for (int pageIndex = 0; pageIndex < totalPages; pageIndex++)
        {
            var startIndex = pageIndex * rowsPerPage;
            var itemsForPage = sortedItems
                .Skip(startIndex)
                .Take(rowsPerPage)
                .ToList();

            var isLastPage = pageIndex == totalPages - 1;

            pages.Add(new InvoicePage
            {
                PageNumber = pageIndex + 1,
                TotalPages = totalPages,
                Header = invoice,
                Items = itemsForPage,
                IsLastPage = isLastPage,
                IsFirstPage = pageIndex == 0,
                TotalItems = totalItems
            });
        }

        return pages;
    }
}
