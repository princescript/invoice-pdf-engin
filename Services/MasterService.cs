using System.Text.Json;
using server.Models;
using Server.Models;

namespace server.Services;

public class MasterService
{
    private readonly string dataPath = "Data";


    private List<T> ReadJson<T>(string fileName)
    {
        var path = Path.Combine(dataPath, fileName);

        if (!File.Exists(path))
            return new List<T>();

        var json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<List<T>>(json)
               ?? new List<T>();
    }

    // New Invoice Master
    public List<InvoiceNew> GetInvoicesNew()
    {
        return ReadJson<InvoiceNew>("InvoiceNew.json");
    }

    // Template Master
    public List<Templetes> GetTemplates()
    {
        return ReadJson<Templetes>("Templetes.json");
    }


    // Invoice Column Configuration
    public List<InvoiceColumnConfiguration> GetInvoiceColumns()
    {
        return ReadJson<InvoiceColumnConfiguration>("InvoiceColumnConfiguration.json");
    }

    public List<InvoiceColumnConfiguration> GetActiveUserColumns(int userId)
    {
        var allColumns = GetInvoiceColumns();

        return allColumns
            .Where(c => c.user_id == userId && c.is_visible)
            .OrderBy(c => c.display_order)
            .ToList();
    }


    // User Invoice Mapping
    public List<UserInvoice> GetUserInvoices()
    {
        return ReadJson<UserInvoice>("UserInvoice.json");
    }


    // User Selected Template Mapping
    public List<UserSelectTemplate> GetUserTemplates()
    {
        return ReadJson<UserSelectTemplate>("UserSelectTemplate.json");
    }
}