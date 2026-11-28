using iText.StyledXmlParser.Resolver.Resource;

namespace Cervantes.Web.Helpers;

/// <summary>
/// iText resource loader for report export: the PDF renders only what is inside the HTML. iText decodes inline
/// data: images itself, without calling this; every other URL (remote or local file) is refused.
/// </summary>
public sealed class OfflineResourceRetriever : IResourceRetriever
{
    public Stream? GetInputStreamByUrl(Uri url) => null;

    public byte[]? GetByteArrayByUrl(Uri url) => null;
}
