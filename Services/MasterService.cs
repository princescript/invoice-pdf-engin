using System.Text.Json;
using server.Models;
using Server.Models;

namespace server.Services;

public class MasterService
{
    private readonly string _dataPath;

    public MasterService(IWebHostEnvironment environment)
    {
        _dataPath = Path.Combine(
            environment.ContentRootPath,
            "Data");
    }

    private List<T> ReadJson<T>(string fileName)
    {
        var path = Path.Combine(_dataPath, fileName);

        if (!File.Exists(path))
            return new List<T>();

        var json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<List<T>>(json)
               ?? new List<T>();
    }

    private void WriteJson<T>(
        string fileName,
        List<T> data)
    {
        var path = Path.Combine(_dataPath, fileName);

        var json = JsonSerializer.Serialize(
            data,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(path, json);
    }

    public List<InvoiceNew> GetInvoicesNew()
    {
        return ReadJson<InvoiceNew>("invoiceNew.json");
    }

    public List<Templetes> GetTemplates()
    {
        return ReadJson<Templetes>("Templetes.json");
    }

    public List<InvoiceColumnConfiguration> GetInvoiceColumns()
    {
        return ReadJson<InvoiceColumnConfiguration>(
            "InvoiceColumnConfiguration.json");
    }

    public List<InvoiceColumnConfiguration> GetActiveUserColumns(int userId)
    {
        return GetInvoiceColumns()
            .Where(c => c.user_id == userId && c.is_visible)
            .OrderBy(c => c.display_order)
            .ToList();
    }

    public List<UserInvoice> GetUserInvoices()
    {
        return ReadJson<UserInvoice>("UserInvoice.json");
    }

    public List<UserSelectTemplate> GetUserTemplates()
    {
        return ReadJson<UserSelectTemplate>("UserSelectTemplate.json");
    }

    public List<InvoiceColumnConfiguration> UpdateUserColumns(
        int userId,
        List<InvoiceColumnConfiguration> columns)
    {
        var allColumns = GetInvoiceColumns();

        allColumns.RemoveAll(c => c.user_id == userId);

        var snColumn = columns.FirstOrDefault(
            c => c.column_key == "line");

        if (snColumn == null)
        {
            throw new InvalidOperationException(
                "SN column is required.");
        }

        foreach (var column in columns)
        {
            column.user_id = userId;
        }

        snColumn.is_visible = true;
        snColumn.display_order = 1;

        allColumns.AddRange(columns);

        WriteJson(
            "InvoiceColumnConfiguration.json",
            allColumns);

        return columns
            .OrderBy(c => c.display_order)
            .ToList();
    }
}