using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string bmpImage  = "image.bmp";
        const string outputPdf = "output.pdf";

        // Verify input files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bmpImage))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpImage}");
            return;
        }

        // Load the PDF document
        Document pdfDoc = new Document(inputPdf);

        // Create an ImageStamp from the BMP file
        ImageStamp stamp = new ImageStamp(bmpImage)
        {
            Background = false,
            Width = 200,
            Height = 500,
            // Use absolute positioning (no alignment) and set the lower‑left corner
            HorizontalAlignment = HorizontalAlignment.None,
            VerticalAlignment   = VerticalAlignment.None,
            XIndent = 200,   // distance from the left edge
            YIndent = 200    // distance from the bottom edge when using None alignment
        };

        // Apply the stamp to page 56 (pages are 1‑based)
        pdfDoc.Pages[56].AddStamp(stamp);

        // Save the stamped PDF
        pdfDoc.Save(outputPdf);

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
