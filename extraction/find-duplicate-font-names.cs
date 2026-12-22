// Identify Duplicate Font Names in a PDF
//
// The example loads a PDF, extracts all used fonts, detects font names that appear more than once,
// and writes those duplicate names to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "DuplicateFonts.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the Document is disposed deterministically
        using (Document doc = new Document(inputPath))
        {
            // Retrieve all fonts used in the document via FontUtilities
            Font[] fonts = doc.FontUtilities.GetAllFonts();

            // Count occurrences of each font name (case‑insensitive)
            var fontCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (Font font in fonts)
            {
                string name = font.FontName ?? string.Empty;
                if (fontCounts.ContainsKey(name))
                    fontCounts[name]++;
                else
                    fontCounts[name] = 1;
            }

            // Collect names that appear more than once
            var duplicates = new List<string>();
            foreach (var kvp in fontCounts)
            {
                if (kvp.Value > 1)
                    duplicates.Add(kvp.Key);
            }

            // Write the duplicate font names to a text file
            File.WriteAllLines(outputPath, duplicates);
        }

        Console.WriteLine($"Duplicate font names written to '{outputPath}'.");
    }
}