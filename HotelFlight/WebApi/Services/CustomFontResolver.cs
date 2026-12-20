using PdfSharp.Fonts;

namespace WebApi.Services;

public class CustomFontResolver : IFontResolver
{
    public string DefaultFontName => "Arial";
    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        => new(isBold ? isItalic ? "EmbeddedArialBoldItalic" : "EmbeddedArialBold" : isItalic ? "EmbeddedArialItalic" : "EmbeddedArial");

    public byte[] GetFont(string faceName)
    {
        var file = faceName switch { "EmbeddedArialBold" => "arialbd.ttf", "EmbeddedArialItalic" => "ariali.ttf", "EmbeddedArialBoldItalic" => "arialbi.ttf", _ => "arial.ttf" };
        using var font = typeof(CustomFontResolver).Assembly.GetManifestResourceStream("WebApi.fonts." + file)
            ?? throw new InvalidOperationException("Embedded Arial font is missing.");
        using var output = new MemoryStream();
        font.CopyTo(output);
        return output.ToArray();
    }
}
