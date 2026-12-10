// Extract Font Names from PDF to CSV
//
// Loads a PDF document, retrieves all fonts used via FontUtilities, and writes each font name to a
// CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "FontsCSV.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (var doc = new Document(inputPdfPath))
        {
            // Retrieve all fonts used in the document via FontUtilities
            Font[] fonts = doc.FontUtilities.GetAllFonts();

            using (var writer = new StreamWriter(outputCsvPath, false))
            {
                // CSV header
                writer.WriteLine("FontName");

                // Write each font name to the CSV file
                foreach (var font in fonts)
                {
                    // FontName can be null for some font objects; guard against it
                    string name = font.FontName ?? string.Empty;
                    writer.WriteLine(name);
                }
            }

            Console.WriteLine($"Exported {fonts.Length} font name(s) to '{outputCsvPath}'.");
        }
    }
}
