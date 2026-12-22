// Extract and Group Embedded Fonts from PDF by Font Name
//
// Loads a PDF, retrieves all fonts, groups them by their FontName, and saves each embedded font to
// separate .ttf files named after the font (adding an index when multiple fonts share the same
// name).
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputFolder = "ExtractedFonts";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        using (Document doc = new Document(inputPath))
        {
            // Get all fonts used in the document (core API)
            Font[] fonts = doc.FontUtilities.GetAllFonts();

            // Group by the font name (e.g., "Arial")
            var fontsByName = fonts.GroupBy(f => f.FontName);

            foreach (var group in fontsByName)
            {
                string safeFontName = MakeFileSystemSafeName(group.Key);
                int index = 0;

                foreach (Font font in group)
                {
                    // Only embedded fonts contain the actual font data that can be saved
                    if (!font.IsEmbedded)
                    {
                        Console.WriteLine($"Skipping non‑embedded font '{font.FontName}'.");
                        continue;
                    }

                    string fileName = safeFontName;
                    if (group.Count() > 1)
                        fileName += $"_{index}";
                    // Default to .ttf – most embedded fonts are TrueType/OpenType
                    fileName += ".ttf";

                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Save the font data to disk
                    using (FileStream fs = File.Create(outputPath))
                    {
                        font.Save(fs);
                    }

                    Console.WriteLine($"Saved font '{font.FontName}' to '{outputPath}'");
                    index++;
                }
            }
        }
    }

    // Replace characters that are invalid in file names with an underscore
    private static string MakeFileSystemSafeName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name;
    }
}
