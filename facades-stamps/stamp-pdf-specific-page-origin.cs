// Stamp PDF on Specific Page with Custom Origin
//
// Demonstrates loading a PDF, calculating a custom stamp origin based on page size, and applying a
// stamp only to page 32 using Aspose.Pdf.Facades.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document to obtain page dimensions.
        using (Document doc = new Document(inputPath))
        {
            const int targetPage = 32; // 1‑based page index

            if (targetPage < 1 || targetPage > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Target page {targetPage} is out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            // Get the size of the target page.
            var pageInfo = doc.Pages[targetPage].PageInfo;
            // SetOrigin expects float, so cast the double values.
            float originX = (float)(pageInfo.Width - 10);   // 10 units from the right edge
            float originY = (float)(pageInfo.Height - 10);  // 10 units from the top edge

            // Build a Facades.Stamp that carries the positioning information.
            // Here we bind the first page of the same PDF as the stamp content –
            // replace with any PDF page, image, or logo as required.
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindPdf(inputPath, 1);          // source PDF + source page for the stamp
            stamp.SetOrigin(originX, originY);    // position on the target page (float overload)
            stamp.Pages = new[] { targetPage };   // apply only to page 32
            stamp.IsBackground = false;          // place stamp in front of existing content

            // Apply the stamp to the document via PdfFileStamp.
            using (PdfFileStamp fileStamp = new PdfFileStamp())
            {
                fileStamp.BindPdf(inputPath);
                fileStamp.AddStamp(stamp);      // AddStamp takes a single Stamp argument
                fileStamp.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved with stamp origin set on page 32: {outputPath}");
    }
}
