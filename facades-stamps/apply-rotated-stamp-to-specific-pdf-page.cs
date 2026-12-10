// Apply Rotated Stamp to a Specific PDF Page
//
// Demonstrates how to create a stamp from a PDF page, set its size and rotation, target it to page
// 46, and apply it to the same document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Create a Stamp that defines *what* will be stamped and *how* it will
        //    appear (size, rotation, target pages, etc.).
        // ---------------------------------------------------------------------
        // In this example we use the first page of the source PDF as the stamp
        // content.  You can replace this with an image, logo, or any other
        // supported source (BindImage, BindLogo, BindTextState, …).
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, 1);               // source of the stamp (page 1)
        stamp.SetImageSize(150, 400);               // stamp width = 150, height = 400
        stamp.Rotation = 270;                       // rotate 270° clockwise
        stamp.Pages = new[] { 46 };                 // apply only to page 46 of target
        stamp.IsBackground = false;                // place stamp in front of content
        stamp.SetOrigin(0, 0);                      // optional – top‑left corner (0,0)

        // ---------------------------------------------------------------------
        // 2. Apply the configured Stamp to the target PDF using PdfFileStamp.
        // ---------------------------------------------------------------------
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);          // target PDF
            fileStamp.AddStamp(stamp);              // single‑argument call
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
