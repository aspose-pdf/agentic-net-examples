// Apply a Scaled PDF Stamp to a Specific Page
//
// Shows how to load a PDF, compute one‑third of a page's width and height, create a stamp of that
// size, and apply it only to page 33 using the PdfFileStamp facade.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";
        const int targetPage = 33; // 1‑based page number

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document to obtain the dimensions of the target page
        using (Document doc = new Document(inputPath))
        {
            if (targetPage < 1 || targetPage > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPage} is out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPage];
            double pageWidth = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;

            // Desired stamp size – one‑third of the page dimensions
            // SetImageSize expects float, so cast the double values
            float stampWidth = (float)(pageWidth / 3.0);
            float stampHeight = (float)(pageHeight / 3.0);

            // Build the stamp (Facades API)
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            // Use the same PDF page as the stamp source
            stamp.BindPdf(inputPath, targetPage);
            // Apply the stamp only to the target page of the destination document
            stamp.Pages = new[] { targetPage };
            // Position – top‑left corner (origin at 0,0). Adjust if needed.
            stamp.SetOrigin(0, 0);
            // Set the size of the stamp (float parameters)
            stamp.SetImageSize(stampWidth, stampHeight);

            // Apply the stamp to the document
            using (PdfFileStamp fileStamp = new PdfFileStamp())
            {
                fileStamp.BindPdf(inputPath);
                fileStamp.AddStamp(stamp);
                fileStamp.Save(outputPath);
            }
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPath}'.");
    }
}
