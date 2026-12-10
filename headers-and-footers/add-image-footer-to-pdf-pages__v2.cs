// Add Image Footer to PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, create an ImageStamp from a PNG, position it as a
// bottom‑center footer, apply it to every page, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string footerPngPath = "footer.png";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(footerPngPath))
        {
            Console.Error.WriteLine($"Footer image not found: {footerPngPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Create an ImageStamp from the PNG file
            ImageStamp footerStamp = new ImageStamp(footerPngPath)
            {
                // Position the stamp at the bottom center of each page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Bottom,
                // Optional: add a small margin from the bottom edge
                BottomMargin        = 10
                // No ScaleProportionally property – the stamp keeps its original size by default
            };

            // Apply the stamp to every page in the document
            foreach (Page page in pdfDoc.Pages)
            {
                page.AddStamp(footerStamp);
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Footer added and saved to '{outputPdfPath}'.");
    }
}
