using PdfSharp.Fonts;

// Compatibility entry point used by the existing PDF services.
public sealed class CustomFontResolver : IFontResolver
{
    private readonly WebApi.Services.CustomFontResolver resolver = new();
    public static void Apply() => GlobalFontSettings.FontResolver = new CustomFontResolver();
    public byte[] GetFont(string faceName) => resolver.GetFont(faceName);
    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        => resolver.ResolveTypeface(familyName, isBold, isItalic);
}
