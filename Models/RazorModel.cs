namespace server.Models;

public class InvoiceTemplateModel
{
    public SellerTemplateModel Seller { get; set; } = new();
    public BuyerTemplateModel Buyer { get; set; } = new();
    public InvoiceTemplateInfo Invoice { get; set; } = new();

    public InvoicePageTemplateModel Page { get; set; } = new();

    public List<InvoiceColumnConfiguration> Columns { get; set; } = [];

    public string QrCodeSvg { get; set; } = string.Empty;
}
public class SellerTemplateModel
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Phone { get; set; } = "";
    public string GST { get; set; } = "";
    public string DrugLicense { get; set; } = "";
}
public class BuyerTemplateModel
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string GST { get; set; } = "";
    public string DrugLicense { get; set; } = "";
    public string MRName { get; set; } = "";
}
public class InvoiceTemplateInfo
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Date { get; set; } = "";
    public string Type { get; set; } = "";
    public string Remarks { get; set; } = "";
    public decimal PartyBalance { get; set; }
}
public class InvoicePageTemplateModel
{
    public int Number { get; set; }

    public int TotalPages { get; set; }

    public bool IsFirstPage { get; set; }

    public bool IsLastPage { get; set; }

    public string ContinuationText { get; set; } = "";

    public List<InvoiceItemTemplateModel> Items { get; set; } = [];

    public InvoiceSummaryTemplateModel? Summary { get; set; }

    public List<string> Terms { get; set; } = [];

    public decimal BroughtForward { get; set; }
    public decimal CarriedForward { get; set; }

    public bool HasBroughtForward =>
        Number > 1 && BroughtForward != 0m;

    public bool HasCarriedForward =>
        !IsLastPage && CarriedForward != 0m;
}
public class InvoiceItemTemplateModel
{
    public int Line { get; set; }

    public string ProductName { get; set; } = "";

    public decimal Quantity { get; set; }
    public decimal FreeQuantity { get; set; }

    public string Packing { get; set; } = "";
    public string BatchNumber { get; set; } = "";
    public string Expiry { get; set; } = "";
    public string HsnCode { get; set; } = "";

    public decimal Mrp { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxableAmount { get; set; }

    public decimal CgstPercent { get; set; }
    public decimal SgstPercent { get; set; }

    public string GstFormatted { get; set; } = "";

}

public class InvoiceSummaryTemplateModel
{
    public string TotalItemCount { get; set; } = "";

    public decimal SubTotal { get; set; }
    public decimal CashDiscount { get; set; }
    public decimal TaxableAmount { get; set; }

    public decimal Cgst { get; set; }
    public decimal Sgst { get; set; }

    public decimal NetPayable { get; set; }

    public string AmountInWords { get; set; } = "";
}