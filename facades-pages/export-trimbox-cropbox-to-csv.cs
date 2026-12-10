// Export TrimBox and CropBox of a PDF Page to CSV
//
// Loads a PDF, retrieves the TrimBox and CropBox dimensions of a specified page, and writes those
// values to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "page3_boxes.csv";
        const int pageNumber = 3; // 1‑based index used by Aspose.Pdf

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document (Document provides access to page boxes)
        Document pdfDocument = new Document(pdfPath);

        if (pageNumber < 1 || pageNumber > pdfDocument.Pages.Count)
        {
            Console.Error.WriteLine($"Invalid page number {pageNumber}. Document has {pdfDocument.Pages.Count} pages.");
            return;
        }

        // Retrieve TrimBox and CropBox for the specified page
        Page page = pdfDocument.Pages[pageNumber];
        Aspose.Pdf.Rectangle trimBox = page.TrimBox;
        Aspose.Pdf.Rectangle cropBox = page.CropBox;

        // Export the box dimensions to a CSV file
        using (StreamWriter writer = new StreamWriter(csvPath))
        {
            writer.WriteLine("PageNumber,TrimBox_LLX,TrimBox_LLY,TrimBox_URX,TrimBox_URY,CropBox_LLX,CropBox_LLY,CropBox_URX,CropBox_URY");
            writer.WriteLine($"{pageNumber},{trimBox.LLX},{trimBox.LLY},{trimBox.URX},{trimBox.URY},{cropBox.LLX},{cropBox.LLY},{cropBox.URX},{cropBox.URY}");
        }

        Console.WriteLine($"Page {pageNumber} box sizes exported to '{csvPath}'.");
    }
}
