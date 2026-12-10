// Set Stamp Origin on a Specific PDF Page
//
// Shows how to load a PDF, calculate a quarter‑page offset, create a stamp, position it on page 31,
// and save the stamped document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;                     // Document, PageInfo
using Aspose.Pdf.Facades;            // PdfFileStamp, Stamp

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "stamped_output.pdf";
        const int    targetPage = 31; // page on which the stamp origin will be set

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF as a Document to obtain page dimensions
        Document doc = new Document(inputPath);
        if (targetPage < 1 || targetPage > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Target page {targetPage} is out of range (1‑{doc.Pages.Count}).");
            return;
        }

        // Retrieve the size of the target page
        PageInfo pageInfo = doc.Pages[targetPage].PageInfo;
        float originX = (float)(pageInfo.Width  / 4.0);
        float originY = (float)(pageInfo.Height / 4.0);

        // Create a Stamp object – here we reuse the first page of the same PDF as the stamp content.
        // In a real scenario replace "input.pdf", 1 with the path/page of the actual stamp source.
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, 1);          // source PDF + page used as stamp content
        stamp.SetOrigin(originX, originY);    // position of the stamp on the target page
        stamp.Pages = new[] { targetPage };   // apply only to the desired page
        stamp.IsBackground = false;          // place stamp in front of existing content (true = behind)

        // Apply the stamp to the target PDF
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(stamp);        // single‑argument AddStamp
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
