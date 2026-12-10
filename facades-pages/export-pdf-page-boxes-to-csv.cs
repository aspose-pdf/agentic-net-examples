// Export PDF Page Trim and Art Box Sizes to CSV
//
// Loads a PDF, retrieves the TrimBox and ArtBox (or MediaBox fallback) of a specific page, and
// writes the dimensions to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page_boxes.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document (Document provides access to page boxes)
        Document doc = new Document(inputPdfPath);

        int pageNumber = 4; // 1‑based indexing

        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page number {pageNumber} is out of range. Document has {doc.Pages.Count} pages.");
            return;
        }

        Page page = doc.Pages[pageNumber];

        // TrimBox and ArtBox may be null if they are not defined in the PDF.
        // In such cases fall back to MediaBox which is always present.
        Aspose.Pdf.Rectangle trimBox = page.TrimBox ?? page.MediaBox;
        Aspose.Pdf.Rectangle artBox  = page.ArtBox  ?? page.MediaBox;

        // Export the box dimensions to a CSV file
        using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
        {
            writer.WriteLine("PageNumber,TrimBoxLLX,TrimBoxLLY,TrimBoxURX,TrimBoxURY,ArtBoxLLX,ArtBoxLLY,ArtBoxURX,ArtBoxURY");
            writer.WriteLine($"{pageNumber},{trimBox.LLX},{trimBox.LLY},{trimBox.URX},{trimBox.URY},{artBox.LLX},{artBox.LLY},{artBox.URX},{artBox.URY}");
        }

        Console.WriteLine($"Page {pageNumber} box sizes have been written to '{outputCsvPath}'.");
    }
}
