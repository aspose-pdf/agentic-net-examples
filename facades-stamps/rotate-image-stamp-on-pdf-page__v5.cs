// Rotate and Place Image Stamp on Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, create an image stamp, rotate it 45°, set its origin
// to (100,100), apply it to page 43 as a foreground element, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileStamp, Stamp

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampImage = "stamp.png"; // path to the stamp image

        // Verify files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Create a stamp that supports rotation, origin and background flag
        var stamp = new Stamp();
        stamp.BindImage(stampImage);          // bind the image to the stamp
        stamp.SetOrigin(100f, 100f);          // set lower‑left corner at (100,100)
        stamp.Rotation = 45f;                // rotate 45 degrees
        stamp.IsBackground = false;          // place in foreground (over page content)
        stamp.Pages = new[] { 43 };           // apply to page 43 (1‑based index)

        // Apply the stamp to the PDF
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(stamp);        // AddStamp takes a single Stamp argument
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
