// Apply Sized Stamp to a PDF Page
//
// Demonstrates loading a PDF, creating a stamp from another page, setting its size to 300 × 300
// points, applying it to page 36, and saving the result.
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
        const int targetPage = 36;
        // Set size literals as float to match SetImageSize signature
        const float stampWidth = 300f;
        const float stampHeight = 300f;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Build the stamp that will be placed on the target page.
        // In this example the first page of the same PDF is used as the stamp source.
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, 1);                     // source PDF + source page number
        stamp.SetImageSize(stampWidth, stampHeight);    // size of the stamp on the target page (float parameters)
        stamp.Pages = new[] { targetPage };             // page(s) that will receive the stamp
        stamp.IsBackground = false;                     // place stamp in front of existing content

        // Apply the stamp to the document.
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp);   // AddStamp takes a single Stamp argument
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp of size {stampWidth}x{stampHeight} applied to page {targetPage} and saved as '{outputPath}'.");
    }
}
