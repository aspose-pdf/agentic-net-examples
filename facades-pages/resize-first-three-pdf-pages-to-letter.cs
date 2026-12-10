// Resize First Three PDF Pages to Letter Size
//
// Shows how to load a PDF with Aspose.Pdf, set the dimensions of pages 1‑3 to Letter size, and save
// the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document.
            Document pdfDocument = new Document(inputPath);

            // Define Letter page size in points (1 inch = 72 points).
            const double letterWidth = 8.5 * 72; // 612 points
            const double letterHeight = 11 * 72; // 792 points

            // Apply Letter size to pages 1‑3 (1‑based indexing).
            int maxPage = Math.Min(3, pdfDocument.Pages.Count);
            for (int i = 1; i <= maxPage; i++)
            {
                pdfDocument.Pages[i].PageInfo.Width = letterWidth;
                pdfDocument.Pages[i].PageInfo.Height = letterHeight;
            }

            // Save the modified PDF.
            pdfDocument.Save(outputPath);

            Console.WriteLine($"Pages 1‑{maxPage} resized to Letter and saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
