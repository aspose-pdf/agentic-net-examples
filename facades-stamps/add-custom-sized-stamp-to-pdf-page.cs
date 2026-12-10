// Add Custom-Sized Stamp to PDF Page
//
// Shows how to use Aspose.Pdf.Facades PdfFileStamp to bind a PDF, create a stamp from a source
// page, set its size to 500 × 200 points, apply it to page 29, and save the stamped document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the target PDF that will receive the stamp
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);

            // Create a Stamp object that defines what will be stamped
            // Here we use the first page of the same PDF as the stamp source –
            // replace the path/page number with your own stamp source if needed.
            Stamp stamp = new Stamp();
            stamp.BindPdf(inputPath, 1);          // source PDF + source page
            stamp.Pages = new[] { 29 };           // target page(s) to receive the stamp
            stamp.SetImageSize(500, 200);         // set stamp size to 500x200 points
            stamp.IsBackground = false;          // place stamp in front of existing content
            stamp.SetOrigin(0, 0);                // optional – position (lower‑left corner)

            // Apply the configured stamp to the target document
            fileStamp.AddStamp(stamp);

            // Save the stamped PDF
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
