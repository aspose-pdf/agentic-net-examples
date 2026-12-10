// Center a Stamp on Page 14 of a PDF
//
// Shows how to load a PDF, compute the centre of page 14, and apply a stamp whose origin is set to
// that centre using Aspose.Pdf.Facades.PdfFileStamp.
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
        const string outputPath = "output_centered_stamp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF to obtain page dimensions (pages are 1‑based)
        float centerX, centerY;
        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("The document has fewer than 14 pages.");
                return;
            }

            Page page14 = doc.Pages[14];
            // PageInfo.Width/Height give the page size in points
            centerX = (float)(page14.PageInfo.Width / 2.0);
            centerY = (float)(page14.PageInfo.Height / 2.0);
        }

        // Apply a stamp to page 14, positioning its origin at the page centre.
        // The stamp content is taken from page 14 of the same document (you can bind any other PDF page or image).
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);

            // Configure the stamp (Aspose.Pdf.Facades.Stamp, not Aspose.Pdf.Stamp)
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            // Use page 14 of the source PDF as the stamp graphic/content
            stamp.BindPdf(inputPath, 14);
            // Position the stamp – origin is relative to the lower‑left corner of the target page
            stamp.SetOrigin(centerX, centerY);
            // Apply the stamp only to page 14 of the target document
            stamp.Pages = new[] { 14 };
            // Place the stamp in front of existing content (false = foreground)
            stamp.IsBackground = false;

            // Add the configured stamp to the file stamp processor
            fileStamp.AddStamp(stamp);
            // Save the result
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
