// Export PDF Page Box Sizes to CSV
//
// Loads a PDF, reads the MediaBox, CropBox, BleedBox, TrimBox, and ArtBox of page 5, and writes
// their coordinates to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page5_boxes.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document. No need for PdfPageEditor when we only read page boxes.
        Document pdfDocument = new Document(inputPdfPath);

        // Page number is 5 (Aspose.Pdf uses 1‑based indexing)
        int pageNumber = 5;

        if (pageNumber < 1 || pageNumber > pdfDocument.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
            return;
        }

        Page page = pdfDocument.Pages[pageNumber];

        // Prepare CSV output
        using (StreamWriter writer = new StreamWriter(outputCsvPath, false, Encoding.UTF8))
        {
            // Write CSV header
            writer.WriteLine("BoxType,LowerLeftX,LowerLeftY,UpperRightX,UpperRightY");

            // Local helper to write a rectangle if it is defined
            void WriteBox(string name, Rectangle rect)
            {
                if (rect != null)
                {
                    writer.WriteLine($"{name},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                }
            }

            // Export the standard PDF page boxes. In the current Aspose.Pdf API the box
            // properties are exposed directly on the Page object, not via PageInfo.
            WriteBox("MediaBox", page.MediaBox);
            WriteBox("CropBox",   page.CropBox);
            WriteBox("BleedBox", page.BleedBox);
            WriteBox("TrimBox",  page.TrimBox);
            WriteBox("ArtBox",   page.ArtBox);
        }

        Console.WriteLine($"Box sizes for page {pageNumber} have been exported to '{outputCsvPath}'.");
    }
}
