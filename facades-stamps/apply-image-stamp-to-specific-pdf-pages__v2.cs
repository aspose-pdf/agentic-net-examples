// Apply Image Stamp to Specific PDF Pages
//
// Shows how to load a PDF with PdfFileStamp, create an image stamp, assign it to pages 2, 4, 6, and
// 8, and save the resulting stamped PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string stampPath = "stamp.png";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Configure the image stamp using the Facades API (PdfFileStamp works with Aspose.Pdf.Facades.Stamp)
        var imageStamp = new Aspose.Pdf.Facades.Stamp();
        imageStamp.BindImage(stampPath);          // bind the PNG as the stamp content
        imageStamp.Opacity = 0.5f;                // semi‑transparent
        imageStamp.IsBackground = false;         // place on top of existing page content
        imageStamp.Pages = new[] { 2, 4, 6, 8 };   // pages that will receive the stamp

        // If you need the stamp centred you can calculate the origin per page, but it is optional for this example.
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);   // load the target PDF
            pdfStamp.AddStamp(imageStamp); // add the prepared stamp
            pdfStamp.Save(outputPath);     // write the result
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
