// Extract Font Names from PDF and Export to JSON
//
// Loads a PDF, retrieves all fonts used in the document, writes the font names to a JSON file, and
// saves the original PDF unchanged.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string jsonPath      = "FontsOutput.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Retrieve all fonts used in the document via FontUtilities
            Aspose.Pdf.Text.Font[] fonts = doc.FontUtilities.GetAllFonts();
            List<string> fontNames = new List<string>();
            foreach (var font in fonts)
            {
                // Font.FontName contains the name of the font
                if (!string.IsNullOrEmpty(font.FontName))
                {
                    fontNames.Add(font.FontName);
                }
            }

            // Export the font names to a JSON file
            string json = JsonSerializer.Serialize(fontNames, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Exported {fontNames.Count} font names to '{jsonPath}'.");

            // Save the PDF unchanged
            doc.Save(outputPdfPath);
            Console.WriteLine($"Unchanged PDF saved to '{outputPdfPath}'.");
        }
    }
}
