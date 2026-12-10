// Center Stamp on Specific PDF Page
//
// Demonstrates how to load a PDF, calculate the centre of a given page, create a stamp from that
// page, set its origin to the centre, and save the modified document using PdfFileStamp.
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
        const int targetPage = 33;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document to obtain page dimensions
        double pageWidth, pageHeight;
        using (Document doc = new Document(inputPath))
        {
            if (targetPage < 1 || targetPage > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPage} out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPage];
            pageWidth = page.PageInfo.Width;
            pageHeight = page.PageInfo.Height;
        }

        // ------------------------------------------------------------
        // Build a Stamp object – this is where positioning is defined.
        // ------------------------------------------------------------
        // In this example we reuse the same PDF page as the stamp content.
        // Any other source (image, another PDF, text, etc.) can be bound here.
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, targetPage);          // source of the stamp (page 33 of the same file)
        // SetOrigin expects float values – cast the double calculations to float.
        stamp.SetOrigin((float)(pageWidth / 2), (float)(pageHeight / 2)); // centre of the target page
        stamp.Pages = new[] { targetPage };            // apply only to page 33
        stamp.IsBackground = false;                    // place stamp in front of existing content

        // ------------------------------------------------------------
        // Apply the stamp to the original document using PdfFileStamp.
        // ------------------------------------------------------------
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);   // document that will receive the stamp
            fileStamp.AddStamp(stamp);       // single‑argument call as required by the API
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp origin set to centre of page {targetPage} and saved as '{outputPath}'.");
    }
}
