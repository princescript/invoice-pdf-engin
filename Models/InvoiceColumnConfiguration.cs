namespace server.Models
{
    public class InvoiceColumnConfiguration
    {
        public int id { get; set; }

        public int user_id { get; set; }

        public string column_key { get; set; } = string.Empty;

        public string column_name { get; set; } = string.Empty;

        public bool is_visible { get; set; } = true;

        public int display_order { get; set; }

        public DateTime created_date { get; set; } = DateTime.UtcNow;
    }
}