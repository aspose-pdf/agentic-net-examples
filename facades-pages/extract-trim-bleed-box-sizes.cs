// Extract Trim and Bleed Box Sizes from a PDF Page
//
// Shows how to open a PDF with Aspose.Pdf, read the TrimBox and BleedBox of a given page, and
// export the box dimensions to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Core API for accessing page boxes

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page_boxes.csv";
        const int targetPage = 12; // Aspose.Pdf uses 1‑based page indexing

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF using the core Document API (PdfPageEditor does not expose page‑box info)
            Document pdfDocument = new Document(inputPdfPath);

            if (targetPage < 1 || targetPage > pdfDocument.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPage} is out of range. Document has {pdfDocument.Pages.Count} pages.");
                return;
            }

            // Retrieve the page object
            Page page = pdfDocument.Pages[targetPage];

            // TrimBox and BleedBox are Aspose.Pdf.Rectangle objects.
            // They are always available; if a box is not defined the rectangle will have zero size.
            Rectangle trimBox = page.TrimBox;
            Rectangle bleedBox = page.BleedBox;

            // Export the box dimensions to a CSV file.
            using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false))
            {
                // Header row
                csvWriter.WriteLine(
                    "PageNumber,TrimBox_LLX,TrimBox_LLY,TrimBox_URX,TrimBox_URY," +
                    "BleedBox_LLX,BleedBox_LLY,BleedBox_URX,BleedBox_URY");

                // Data row
                csvWriter.WriteLine(
                    $"{targetPage}," +
                    $"{trimBox.LLX},{trimBox.LLY},{trimBox.URX},{trimBox.URY}," +
                    $"{bleedBox.LLX},{bleedBox.LLY},{bleedBox.URX},{bleedBox.URY}");
            }

            Console.WriteLine($"Page {targetPage} box data saved to '{outputCsvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
