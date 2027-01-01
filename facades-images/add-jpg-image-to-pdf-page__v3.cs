// Add JPG Image to Specific PDF Page Using PdfFileMend
//
// Shows how to bind an existing PDF with PdfFileMend, insert a JPG image onto page 25 at given
// coordinates, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF, output PDF and image file paths
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath     = "image.jpg";

        // Verify that required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // PdfFileMend does NOT implement IDisposable, so do NOT wrap it in a using block
        PdfFileMend mend = new PdfFileMend();

        // Bind the existing PDF document using a Document instance (required for the AddImage overload)
        using (Document doc = new Document(inputPdfPath))
        {
            mend.BindPdf(doc);
        }

        // Add the JPG image to page 25 at coordinates (250, 250).
        // The overload expects an array of page numbers and a rectangle defined by lower‑left and upper‑right points.
        // Here we place the image in a 100×100 rectangle starting at (250,250).
        int[] targetPages = new int[] { 25 };
        float lowerLeftX = 250f;
        float lowerLeftY = 250f;
        float upperRightX = 350f; // 250 + 100 (example width)
        float upperRightY = 350f; // 250 + 100 (example height)
        mend.AddImage(imagePath, targetPages, lowerLeftX, lowerLeftY, upperRightX, upperRightY);

        // Save the modified PDF to the output path
        mend.Save(outputPdfPath);

        Console.WriteLine($"Image added and PDF saved to '{outputPdfPath}'.");
    }
}
