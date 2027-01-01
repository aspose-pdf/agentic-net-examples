// Add GIF Image to Specific PDF Page Using PdfFileMend
//
// Demonstrates how to bind an existing PDF, insert a GIF image from a stream onto page 44 at given
// coordinates, and save the modified document using Aspose.Pdf.Facades.PdfFileMend.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string gifImagePath  = "image.gif";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(gifImagePath))
        {
            Console.Error.WriteLine($"GIF image not found: {gifImagePath}");
            return;
        }

        // Open the GIF image as a stream (required by the task)
        using (FileStream gifStream = File.OpenRead(gifImagePath))
        {
            // PdfFileMend does not implement IDisposable, so it is not wrapped in a using block
            PdfFileMend pdfMend = new PdfFileMend();

            // Bind the existing PDF document to the PdfFileMend instance
            pdfMend.BindPdf(inputPdfPath);

            // Add the GIF image to page 44 at coordinates (180,180).
            // The AddImage overload expects an array of page numbers and a rectangle
            // defined by lower‑left (llx, lly) and upper‑right (urx, ury) coordinates.
            // Here we place the image with its lower‑left corner at (180,180) and
            // give it a simple 200×200 size (adjust as needed).
            pdfMend.AddImage(
                gifStream,
                new int[] { 44 },          // page numbers array
                180f, 180f,                // lower‑left X and Y
                380f, 380f);               // upper‑right X and Y (200pt width/height)

            // Save the modified PDF to the output file
            pdfMend.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF with added GIF saved to '{outputPdfPath}'.");
    }
}
