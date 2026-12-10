// Set Stamp Origin on a Specific PDF Page
//
// Demonstrates loading a PDF, calculating a stamp position at three‑quarters of the page width and
// height on page 32, and saving the document with the stamp applied.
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
        const int targetPage = 32;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF to obtain page dimensions (pages are 1‑based)
        float originX, originY;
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

            // Calculate origin at (3/4 * width, 3/4 * height) and cast to float (SetOrigin expects float)
            originX = (float)(3 * pageWidth / 4.0);
            originY = (float)(3 * pageHeight / 4.0);
        }

        // ------------------------------------------------------------
        // Configure a Stamp object (the entity that holds positioning info)
        // ------------------------------------------------------------
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the same PDF page as the stamp content – this is just a placeholder.
        // In a real scenario you would bind an image, another PDF page, or text.
        stamp.BindPdf(inputPath, targetPage);
        stamp.SetOrigin(originX, originY);   // Position the stamp (float parameters)
        stamp.Pages = new[] { targetPage }; // Apply only to the required page
        stamp.IsBackground = false;         // Place stamp in front of existing content

        // Apply the stamp using PdfFileStamp
        using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
        {
            pdfFileStamp.BindPdf(inputPath);
            pdfFileStamp.AddStamp(stamp); // AddStamp takes a single Stamp argument
            pdfFileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp origin set and saved to '{outputPath}'.");
    }
}
