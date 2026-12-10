// Extract Font Names from PDF
//
// Loads a PDF document, retrieves all fonts used via FontUtilities, and writes each font name to a
// text report.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string reportPath = "FontsReport.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Retrieve all fonts used in the document
                var fonts = doc.FontUtilities.GetAllFonts();

                // Write font names to the report file
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    foreach (var fontInfo in fonts)
                    {
                        // FontInfo.FontName holds the font name; fallback to a placeholder if null
                        writer.WriteLine(fontInfo.FontName ?? "Unnamed Font");
                    }
                }

                Console.WriteLine($"Font report written to '{reportPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}