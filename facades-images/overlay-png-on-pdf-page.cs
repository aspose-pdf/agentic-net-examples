// Overlay PNG on PDF Page Using CompositingParameters
//
// Shows how to bind an existing PDF with PdfFileMend, overlay a PNG image onto a specific page
// using CompositingParameters and BlendMode, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Drawing; // for BlendMode and CompositingParameters

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";      // source PDF
        const string pngPath = "overlay.png";    // PNG to overlay
        const string outputPath = "output.pdf"; // result PDF

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(pngPath))
        {
            Console.Error.WriteLine($"PNG not found: {pngPath}");
            return;
        }

        // PdfFileMend does NOT implement IDisposable – do NOT wrap in using
        var mend = new PdfFileMend();

        // Bind the existing PDF document
        mend.BindPdf(pdfPath);

        // CompositingParameters requires a BlendMode in the constructor.
        // It does not expose ImagePath, Position or Opacity properties.
        // Position and size are supplied via the AddImage overload that accepts
        // coordinates and dimensions.
        var compParams = new CompositingParameters(BlendMode.Normal);

        // Overlay the PNG onto page 36 at (100,100) using its original dimensions.
        // The overload: AddImage(string imagePath, int[] pages, float x, float y,
        //                         float width, float height, CompositingParameters parameters)
        // Width/Height of 0 means "use the image's native size".
        mend.AddImage(pngPath, new int[] { 36 }, 100f, 100f, 0f, 0f, compParams);

        // Save the modified PDF to the output file
        mend.Save(outputPath);

        Console.WriteLine($"PDF saved with overlay to '{outputPath}'.");
    }
}
