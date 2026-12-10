// Add Image Stamp to PDF Page 25
//
// Loads a PDF, creates an image stamp with no rotation, applies it only to page 25, and saves the
// stamped document.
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
        const string outputPath = "stamped_output.pdf";
        const string stampImagePath = "stamp.png";
        const int targetPage = 25;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        try
        {
            // Configure the stamp (image, position, rotation, target pages)
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(stampImagePath);          // use the PNG as the stamp source
            stamp.SetOrigin(0, 0);                    // bottom‑left corner (no offset)
            stamp.Rotation = 0;                       // no rotation
            stamp.IsBackground = false;               // place on top of existing content
            stamp.Pages = new[] { targetPage };       // apply only to page 25

            // Apply the stamp using PdfFileStamp
            using (var pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPath);
                pdfStamp.AddStamp(stamp);            // the only method that adds a stamp
                pdfStamp.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
