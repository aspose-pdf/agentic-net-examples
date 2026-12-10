// Add Image Stamp and Page Numbers to PDF
//
// Demonstrates how to bind a PDF with PdfFileStamp, apply an image stamp to every page, add default
// page numbers, and save the resulting document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPdfPath = "target.pdf";   // PDF to be stamped
        const string imagePath    = "stamp.png";    // Image stamp file
        const string outputPath   = "combined.pdf"; // Result file

        if (!File.Exists(targetPdfPath))
        {
            Console.Error.WriteLine($"Target PDF not found: {targetPdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image stamp not found: {imagePath}");
            return;
        }

        // Get page count of the target PDF
        int pageCount;
        using (Document doc = new Document(targetPdfPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Create a PdfFileStamp facade and bind the target PDF
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(targetPdfPath);

            // ---------- Image stamp ----------
            var imgStamp = new Aspose.Pdf.Facades.Stamp();
            imgStamp.BindImage(imagePath);               // use the PNG as stamp content
            imgStamp.SetOrigin(0, 0);                    // position (bottom‑left corner)
            // Apply to every page – the default is all pages, but we set it explicitly for clarity
            imgStamp.Pages = Enumerable.Range(1, pageCount).ToArray();
            fileStamp.AddStamp(imgStamp);

            // ---------- Page numbers ----------
            // Add default page numbers ("{0}" is replaced by the current page number).
            // The method applies to all pages automatically; the second argument is the starting number.
            fileStamp.AddPageNumber("{0}", 1);

            // Save the combined PDF
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
