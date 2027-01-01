// Add Image and Caption to Specific PDF Page
//
// Shows how to bind an existing PDF with PdfFileMend, insert an image on page 11 at (250,250), add
// formatted caption text at the same location, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imagePath = "image.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // PdfFileMend does not implement IDisposable, so we manage its lifetime manually.
        PdfFileMend mend = new PdfFileMend();

        // Bind the existing PDF document.
        mend.BindPdf(inputPdf);

        // Add the image to page 11 at coordinates (250,250).
        // The AddImage overload expects a Stream and a rectangle (llx, lly, urx, ury).
        // Here we place the image in a 100x100 box starting at (250,250).
        using (FileStream imgStream = File.OpenRead(imagePath))
        {
            mend.AddImage(imgStream, 11, 250f, 250f, 350f, 350f);
        }

        // Add formatted text "Caption" at the same location.
        var caption = new FormattedText(
            "Caption",
            System.Drawing.Color.Black,                     // fully‑qualified System.Drawing.Color
            Aspose.Pdf.Facades.FontStyle.Helvetica,          // fully‑qualified FontStyle enum from the Facade namespace
            EncodingType.Winansi,
            false,
            12f);

        mend.AddText(caption, 11, 250f, 250f);

        // Save the modified PDF.
        mend.Save(outputPdf);
        mend.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
    }
}
