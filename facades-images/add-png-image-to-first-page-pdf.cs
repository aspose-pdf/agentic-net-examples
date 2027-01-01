// Add PNG Image to First Page of PDF using PdfFileMend
//
// Demonstrates binding an existing PDF, inserting a PNG image from a stream onto page 1 within a
// defined rectangle, and saving the modified PDF using Aspose.Pdf.Facades.PdfFileMend.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imagePath = "image.png";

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

        // PdfFileMend does not implement IDisposable, so no using block.
        PdfFileMend mend = new PdfFileMend();

        // Bind the source PDF.
        mend.BindPdf(inputPdf);

        // Define the rectangle (lower‑left x,y and upper‑right x,y).
        // AddImage expects a single page number (int) and float coordinates.
        const float llx = 50f;   // lower‑left X
        const float lly = 50f;   // lower‑left Y
        const float urx = 300f;  // upper‑right X
        const float ury = 300f;  // upper‑right Y

        // Add the PNG image from a stream to page 1.
        using (FileStream imgStream = File.OpenRead(imagePath))
        {
            mend.AddImage(imgStream, 1, llx, lly, urx, ury);
        }

        // Save the modified PDF.
        mend.Save(outputPdf);

        Console.WriteLine($"Image added and PDF saved to '{outputPdf}'.");
    }
}
