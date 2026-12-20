using System;
using System.IO;
using PdfSharp.Fonts;

namespace ALNASA.PORTAL.Common
{
    /// <summary>Resolves existing report font names to deployed TTF files.</summary>
    public sealed class PortalFontResolver : IFontResolver
    {
        private readonly string _directory;
        public PortalFontResolver(string directory)
        {
            _directory = Path.GetFullPath(directory);
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
        {
            string family = familyName.ToLowerInvariant();
            string stem = family.Contains("consolas") ? "consola" : family.Contains("courier") ? "cour" : family.Contains("times") ? "times" : "arial";
            string suffix = stem == "consola"
                ? bold && italic ? "z" : bold ? "b" : italic ? "i" : ""
                : bold && italic ? "bi" : bold ? "bd" : italic ? "i" : "";
            string file = stem + suffix + ".ttf";
            if (!File.Exists(Path.Combine(_directory, file)))
                throw new FileNotFoundException($"Deploy report font '{file}' in the configured font directory.", file);
            return new FontResolverInfo(file);
        }

        public byte[] GetFont(string faceName)
        {
            if (Path.GetFileName(faceName) != faceName) throw new ArgumentException("Invalid font filename.", nameof(faceName));
            return File.ReadAllBytes(Path.Combine(_directory, faceName));
        }
    }
}
