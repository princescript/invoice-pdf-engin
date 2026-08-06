namespace server.Models;

public class InvoicePage
{
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public InvoiceNew Header { get; set; } = null!;
    public List<Item> Items { get; set; } = new();
    public bool IsLastPage { get; set; }
    public bool IsFirstPage { get; set; }
    public int TotalItems { get; set; }
}


