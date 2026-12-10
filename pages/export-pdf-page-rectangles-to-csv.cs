// Export PDF Page Rectangles to CSV
//
// Demonstrates loading a PDF with Aspose.Pdf, retrieving each page's rectangle coordinates, and
// writing them to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "pages_rectangles.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare CSV file
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // Write CSV header
                writer.WriteLine("Page,LLX,LLY,URX,URY");

                // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    // Retrieve the page rectangle
                    Aspose.Pdf.Rectangle rect = doc.Pages[i].Rect;

                    // Write page number and rectangle coordinates to CSV
                    writer.WriteLine($"{i},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                }
            }
        }

        Console.WriteLine($"Page rectangles saved to '{outputCsvPath}'.");
    }
}