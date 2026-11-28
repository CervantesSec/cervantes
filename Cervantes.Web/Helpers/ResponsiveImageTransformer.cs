using AngleSharp.Dom;
using HtmlToOpenXml;

namespace Cervantes.Web.Helpers;

public sealed class ResponsiveImageTransformer : IHtmlTransformer
{
    public Task TransformAsync(IDocument document, CancellationToken cancellationToken)
    {
        foreach (var img in document.QuerySelectorAll<AngleSharp.Html.Dom.IHtmlImageElement>("//img"))
        {
            var style = img.GetAttribute("style");
            if (style is null) continue;

            var styleDict = style.Split(';')
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Split(':'))
                .Where(p => p.Length == 2)
                .ToDictionary(
                    p => p[0].Trim().ToLower(),
                    p => p[1].Trim(),
                    StringComparer.OrdinalIgnoreCase);

            // Asegurar width:100% si no está definido
            if (!styleDict.ContainsKey("width"))
                styleDict["width"] = "100%";

            // Asegurar height:auto para mantener proporciones
            if (!styleDict.ContainsKey("height"))
                styleDict["height"] = "auto";

            // Asegurar max-width:100% para responsividad
            /*if (!styleDict.ContainsKey("max-width"))
                styleDict["max-width"] = "100%";*/

            // Reconstruir el atributo style
            img.SetAttribute("style", 
                string.Join("; ", styleDict.Select(kv => $"{kv.Key}: {kv.Value}")));
        }

        return Task.CompletedTask;
    }
}