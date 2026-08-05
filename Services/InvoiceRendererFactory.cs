namespace server.Services;

public class InvoiceRendererFactory
{
    private readonly Dictionary<string, IInvoiceRenderer> _renderers;

    public InvoiceRendererFactory(IEnumerable<IInvoiceRenderer> renderers)
    {
        // Build dictionary for O(1) lookup
        _renderers = renderers.ToDictionary(
            r => r.GetType().Name.Replace("Renderer", "").ToLowerInvariant(),
            r => r,
            StringComparer.OrdinalIgnoreCase
        );
    }

    public IInvoiceRenderer GetRenderer(string type)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Renderer type cannot be null or empty", nameof(type));

        var key = type.ToLowerInvariant();

        // Try exact match
        if (_renderers.TryGetValue(key, out var renderer))
            return renderer;

        // Try partial match (e.g., "thermal" matches "Thermal80mm")
        var match = _renderers.FirstOrDefault(r =>
            r.Key.Contains(key, StringComparison.OrdinalIgnoreCase)).Value;

        if (match != null)
            return match;

        throw new ArgumentException(
            $"Unsupported renderer: '{type}'. Available: {string.Join(", ", _renderers.Keys)}"
        );
    }

    public IEnumerable<string> GetAvailableRenderers() => _renderers.Keys;
}