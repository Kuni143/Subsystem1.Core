using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace Subsystem1.Data;

// MVC 5 bound JSON request bodies to action parameters automatically; this keeps that behaviour.
public class JsonBodyValues : IValueProviderFactory
{
    public async Task CreateValueProviderAsync(ValueProviderFactoryContext context)
    {
        var req = context.ActionContext.HttpContext.Request;
        if (req.ContentType?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) != true) return;
        req.EnableBuffering();
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var doc = await JsonDocument.ParseAsync(req.Body);
            Add(values, "", doc.RootElement);
        }
        catch (JsonException) { }
        req.Body.Position = 0;
        context.ValueProviders.Add(new DictionaryProvider(values));
    }

    static void Add(Dictionary<string, string?> v, string key, JsonElement e)
    {
        if (e.ValueKind == JsonValueKind.Object)
            foreach (var p in e.EnumerateObject()) Add(v, key == "" ? p.Name : $"{key}.{p.Name}", p.Value);
        else if (e.ValueKind == JsonValueKind.Array)
        {
            var i = 0;
            foreach (var item in e.EnumerateArray()) Add(v, $"{key}[{i++}]", item);
        }
        else if (e.ValueKind != JsonValueKind.Null) v[key] = e.ToString();
    }

    class DictionaryProvider(Dictionary<string, string?> values)
        : BindingSourceValueProvider(BindingSource.Form)
    {
        public override bool ContainsPrefix(string prefix) => values.Keys.Any(k => prefix == "" ||
            k.Equals(prefix, StringComparison.OrdinalIgnoreCase) ||
            k.StartsWith(prefix + ".", StringComparison.OrdinalIgnoreCase) ||
            k.StartsWith(prefix + "[", StringComparison.OrdinalIgnoreCase));
        public override ValueProviderResult GetValue(string key) => values.TryGetValue(key, out var s)
            ? new ValueProviderResult(s, CultureInfo.InvariantCulture) : ValueProviderResult.None;
    }
}
