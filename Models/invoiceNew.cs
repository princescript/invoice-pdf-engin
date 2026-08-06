namespace server.Models;
public class InvoiceNew
{
    public int invoice_id { get; set; }
    public string invoice_type { get; set; } = string.Empty;
    public string invoice_number { get; set; } = string.Empty;
    public DateOnly invoice_date { get; set; }

    public Seller seller { get; set; } = new();
    public Buyer buyer { get; set; } = new();

    public List<Item> items { get; set; } = [];

    public Summary summary { get; set; } = new();

    public string remarks { get; set; } = string.Empty;
    public decimal? party_balance { get; set; }

    public List<string> terms_and_conditions { get; set; } = [];
}

public class Seller
{
    public string seller_name { get; set; } = string.Empty;
    public string seller_address { get; set; } = string.Empty;
    public string seller_city { get; set; } = string.Empty;
    public string seller_phone { get; set; } = string.Empty;
    public List<string> seller_mobile { get; set; } = [];
    public string seller_gst_number { get; set; } = string.Empty;
    public List<string> seller_drug_licenses { get; set; } = [];
}

public class Buyer
{
    public string buyer_name { get; set; } = string.Empty;
    public string buyer_address { get; set; } = string.Empty;
    public string buyer_city { get; set; } = string.Empty;
    public List<string> buyer_mobile { get; set; } = [];
    public string buyer_gst_number { get; set; } = string.Empty;
    public string buyer_drug_license { get; set; } = string.Empty;
    public string mr_name { get; set; } = string.Empty;
}

public class Item
{
    public int line { get; set; }
    public string product_name { get; set; } = string.Empty;
    public decimal quantity { get; set; }
    public decimal free_quantity { get; set; }
    public string packing { get; set; } = string.Empty;
    public string batch_number { get; set; } = string.Empty;
    public string expiry { get; set; } = string.Empty;
    public string hsn_code { get; set; } = string.Empty;
    public decimal mrp { get; set; }
    public decimal unit_price { get; set; }
    public decimal discount { get; set; }
    public decimal taxable_value { get; set; }
    public Gst gst { get; set; } = new();
}

public class Gst
{
    public decimal cgst_percent { get; set; }
    public decimal sgst_percent { get; set; }
}

public class Summary
{
    public string total_item_count { get; set; } = string.Empty;
    public decimal sub_total { get; set; }
    public decimal cash_discount { get; set; }
    public decimal taxable_amount { get; set; }
    public decimal cgst { get; set; }
    public decimal sgst { get; set; }
    public decimal net_payable { get; set; }
    public string amount_in_words { get; set; } = string.Empty;
}