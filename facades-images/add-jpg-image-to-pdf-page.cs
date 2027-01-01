// Add JPG Image to Specific PDF Page using PdfFileMend
//
// Demonstrates how to bind an existing PDF with PdfFileMend, insert a JPG image onto page two at
// given coordinates, and save the updated PDF.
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
        const string inputPdf = "input.pdf";
        const string imagePath = "image.jpg";
        const string outputPdf = "output.pdf";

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

        try
        {
            // PdfFileMend does not implement IDisposable, so we instantiate it directly.
            PdfFileMend mend = new PdfFileMend();

            // Bind the existing PDF using a Document instance.
            using (Document doc = new Document(inputPdf))
            {
                mend.BindPdf(doc);

                // Add the JPG image to page 2.
                // The overload requires an int[] of page numbers and four float values
                // that define the lower‑left (x, y) and upper‑right (x, y) corners of the image.
                // Here we place the image with its lower‑left corner at (100, 200)
                // and give it a simple size by setting the upper‑right corner to (300, 400).
                mend.AddImage(imagePath, new int[] { 2 }, 100f, 200f, 300f, 400f);
            }

            // Save the modified PDF to a new file.
            mend.Save(outputPdf);

            Console.WriteLine($"Image added and PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
