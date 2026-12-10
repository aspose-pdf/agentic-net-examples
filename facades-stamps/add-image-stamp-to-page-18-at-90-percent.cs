// Add Image Stamp to Page 18 at 90% Position
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileStamp to place an image stamp on page 18 of a PDF,
// positioning it at 90% of the page width and height, and saving the stamped document.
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
        const string inputPdfPath = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string outputPdfPath = "stamped_output.pdf";

        // Verify files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Load the document to obtain page dimensions (page 18)
        Document doc = new Document(inputPdfPath);
        if (doc.Pages.Count < 18)
        {
            Console.Error.WriteLine("The PDF contains fewer than 18 pages.");
            return;
        }

        // Page rectangle – fully qualified type
        Aspose.Pdf.Rectangle pageRect = doc.Pages[18].Rect;

        // Compute origin: 90% of page width/height (stamp size is unknown, so we use the point directly)
        float originX = (float)(pageRect.Width * 0.9);
        float originY = (float)(pageRect.Height * 0.9);

        // Build the Facades Stamp (image based)
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindImage(stampImagePath);          // bind the PNG image
        stamp.SetOrigin(originX, originY);        // position on the page
        stamp.Pages = new[] { 18 };               // apply only to page 18
        stamp.IsBackground = false;              // place on top of existing content (default)
        // Optional: set explicit image size if required, e.g. stamp.SetImageSize(100, 50);

        // Apply the stamp using PdfFileStamp
        using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
        {
            pdfFileStamp.BindPdf(inputPdfPath);
            pdfFileStamp.AddStamp(stamp);        // single‑argument method
            pdfFileStamp.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
