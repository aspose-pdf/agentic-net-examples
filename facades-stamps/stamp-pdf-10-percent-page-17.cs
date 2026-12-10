// Stamp PDF at 10% of Page Size on a Specific Page
//
// Demonstrates loading a PDF, calculating a position that is 10 % of the page width and height, and
// applying a stamp to page 17 using PdfFileStamp.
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

        // Page we want to stamp (1‑based index).
        const int targetPage = 17;

        // Load the PDF with the high‑level Document API to obtain page dimensions.
        Document pdfDoc = new Document(inputPath);
        if (targetPage < 1 || targetPage > pdfDoc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {targetPage} does not exist in the document (pages: {pdfDoc.Pages.Count}).");
            return;
        }
        PageInfo pageInfo = pdfDoc.Pages[targetPage].PageInfo;
        // SetOrigin expects float values, so cast the calculated doubles to float.
        float originX = (float)(pageInfo.Width * 0.10);   // 10 % of page width
        float originY = (float)(pageInfo.Height * 0.10);  // 10 % of page height

        // Configure the stamp.
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.SetOrigin(originX, originY);          // position of the stamp on the target page
        stamp.Pages = new[] { targetPage };        // apply only to the desired page
        // Optional: add a simple text stamp (uncomment if needed)
        // stamp.SetStampText("Sample Stamp");

        // Apply the stamp using PdfFileStamp.
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);          // source PDF to be stamped
            fileStamp.AddStamp(stamp);              // single‑argument overload
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
