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


    public List<InvoiceColumnConfiguration> UpdateUserColumns(
    int userId,
    List<InvoiceColumnConfiguration> columns)
    {
        var allColumns = GetInvoiceColumns();

        // Remove old configuration
        allColumns.RemoveAll(c => c.user_id == userId);

        // SN must exist and must always be visible
        var snColumn = columns.FirstOrDefault(
            c => c.column_key == "line");

        if (snColumn == null)
        {
            throw new InvalidOperationException(
                "SN column is required.");
        }

        snColumn.user_id = userId;
        snColumn.is_visible = true;
        snColumn.display_order = 1;

        // Set user ID from server
        foreach (var column in columns)
        {
            column.user_id = userId;
        }

        allColumns.AddRange(columns);

        WriteJson(
            "InvoiceColumnConfiguration.json",
            allColumns);

        return columns
            .OrderBy(c => c.display_order)
            .ToList();
    }
    private void WriteJson<T>(
    string fileName,
    List<T> data)
    {
        var path = Path.Combine(dataPath, fileName);

        var json = JsonSerializer.Serialize(
            data,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(path, json);
    }
}