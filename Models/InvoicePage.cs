using server.Models;

public class InvoicePage
{
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public bool IsFirstPage { get; set; }
    public bool IsLastPage { get; set; }
    public InvoiceNew Header { get; set; } = new();
    public List<Item> Items { get; set; } = [];
    public int TotalItems { get; set; }

    // Running taxable total before this page
    public decimal BroughtForward { get; set; }

    // Running taxable total including this page
    public decimal CarriedForward { get; set; }
}