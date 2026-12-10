// Apply Full-Page Stamp to a Specific PDF Page
//
// Demonstrates how to load a PDF, retrieve the dimensions of page 38, create a stamp that covers
// the entire page, and apply it only to that page using Aspose.Pdf.Facades.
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

        // Load the PDF to obtain the dimensions of page 38
        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 38)
            {
                Console.Error.WriteLine("The document contains fewer than 38 pages.");
                return;
            }

            Page page38 = doc.Pages[38];
            // Aspose.Pdf uses double for page dimensions, but Stamp.SetImageSize expects float.
            float pageWidth = (float)page38.PageInfo.Width;
            float pageHeight = (float)page38.PageInfo.Height;

            // Build a Stamp that uses page 38 as its content and covers the whole page
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindPdf(inputPath, 38);          // source PDF page for the stamp
            stamp.SetOrigin(0, 0);                 // lower‑left corner of the target page
            // Scale the stamp to the exact size of the target page (float parameters)
            stamp.SetImageSize(pageWidth, pageHeight);
            stamp.Pages = new[] { 38 };            // apply only to page 38
            stamp.IsBackground = false;            // place on top of existing content

            // Apply the stamp using PdfFileStamp
            using (PdfFileStamp fileStamp = new PdfFileStamp())
            {
                fileStamp.BindPdf(inputPath);
                fileStamp.AddStamp(stamp);
                fileStamp.Save(outputPath);
            }
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
