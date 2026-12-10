// Rotate and Apply Stamp to a Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, create a stamp from a page, rotate it 150 degrees,
// apply it only to page 24, and save the modified document.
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
        const string outputPath = "rotated_stamp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF and apply a rotated stamp on page 24.
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            // Bind the target PDF that will receive the stamp.
            fileStamp.BindPdf(inputPath);

            // Configure the stamp.
            // Here we use the first page of the same PDF as the stamp content.
            // You can replace the source path/page with any other PDF page or image.
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindPdf(inputPath, 1);          // stamp content (first page of input.pdf)
            stamp.Rotation = 150;                 // rotate the stamp 150 degrees
            stamp.Pages = new[] { 24 };           // apply only to page 24
            stamp.IsBackground = false;           // place stamp in front of existing content
            stamp.SetOrigin(0, 0);                // optional: position at lower‑left corner

            // Add the configured stamp to the PDF.
            fileStamp.AddStamp(stamp);

            // Save the modified PDF.
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Rotated stamp saved to '{outputPath}'.");
    }
}
