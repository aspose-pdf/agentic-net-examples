// Apply Background Stamp to All PDF Pages
//
// Shows how to use Aspose.Pdf.Facades.Stamp with IsBackground set to true to stamp every page of a
// PDF and save the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document only to obtain the page count (optional)
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // ------------------------------------------------------------
        // Create a Stamp object – this is where IsBackground lives.
        // BindPdf ties the stamp content to a source PDF page (here we reuse
        // the first page of the same document, but any PDF/image can be used).
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, 1);          // source page for the stamp
        stamp.IsBackground = true;            // place stamp behind existing content
        stamp.Pages = Enumerable.Range(1, pageCount).ToArray(); // all pages

        // ------------------------------------------------------------
        // Apply the stamp using PdfFileStamp. All configuration is on the
        // Stamp instance; PdfFileStamp only orchestrates the operation.
        // ------------------------------------------------------------
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(stamp);        // single‑argument overload
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
