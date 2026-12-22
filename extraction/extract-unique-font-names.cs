// Extract Unique Font Names from PDF
//
// Loads a PDF document, gathers all distinct font names used in the file, and writes them to a
// plain‑text file. Demonstrates basic use of Aspose.Pdf to inspect document fonts.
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
        const string outputPath = "UniqueFonts.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Collect unique font names (case‑insensitive)
                HashSet<string> uniqueFonts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Document.FontUtilities.GetAllFonts() returns an array of Aspose.Pdf.Text.Font objects
                Font[] fonts = doc.FontUtilities.GetAllFonts();
                foreach (Font font in fonts)
                {
                    if (!string.IsNullOrEmpty(font.FontName))
                        uniqueFonts.Add(font.FontName);
                }

                // Write the distinct font names to a plain‑text file
                File.WriteAllLines(outputPath, uniqueFonts);
            }

            Console.WriteLine($"Unique font list saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
