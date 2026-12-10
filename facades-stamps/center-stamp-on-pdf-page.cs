// Center a Stamp on a Specific PDF Page using PdfFileStamp
//
// Shows how to load a PDF, calculate the center coordinates for a 100×50 stamp on page 7, and apply
// the stamp with Aspose.Pdf.Facades.PdfFileStamp.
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
        const string stampImagePath = "stamp.png"; // <-- replace with your stamp image or PDF page

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Load the source PDF to obtain page dimensions (page 7)
        double pageWidth, pageHeight;
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based indexing for pages
            Page page = doc.Pages[7];
            pageWidth = page.PageInfo.Width;
            pageHeight = page.PageInfo.Height;
        }

        // Desired stamp size
        const float stampWidth = 100.0f;
        const float stampHeight = 50.0f;

        // Compute the lower‑left origin so the stamp is centered on the page
        float originX = (float)((pageWidth - stampWidth) / 2.0);
        float originY = (float)((pageHeight - stampHeight) / 2.0);

        // ------------------------------------------------------------
        // Configure the Facade Stamp (holds all positioning information)
        // ------------------------------------------------------------
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the visual content of the stamp – here an image file
        stamp.BindImage(stampImagePath);
        // Set the size of the stamp (width, height)
        stamp.SetImageSize(stampWidth, stampHeight);
        // Position the stamp (lower‑left corner)
        stamp.SetOrigin(originX, originY);
        // Apply the stamp only to page 7
        stamp.Pages = new[] { 7 };
        // Place the stamp in front of existing content (false = foreground)
        stamp.IsBackground = false;

        // ------------------------------------------------------------
        // Apply the stamp to the PDF using PdfFileStamp
        // ------------------------------------------------------------
        using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
        {
            pdfFileStamp.BindPdf(inputPath);   // source PDF
            pdfFileStamp.AddStamp(stamp);      // single‑argument call
            pdfFileStamp.Save(outputPath);     // persist the result
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPath}'.");
    }
}
