// Add Image Watermark with FloatingBox to PDF Page
//
// Demonstrates loading a PDF, creating a FloatingBox with a background image as a watermark,
// positioning it on the first page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string watermarkPath = "watermark.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(watermarkPath))
        {
            Console.Error.WriteLine($"Watermark image not found: {watermarkPath}");
            return;
        }

        // Load the PDF.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Open the image stream – it must stay open until the document is saved.
            using (FileStream imgStream = new FileStream(watermarkPath, FileMode.Open, FileAccess.Read))
            {
                // Create an Aspose.Pdf.Image and assign the stream.
                Image watermarkImg = new Image { ImageStream = imgStream };

                // Get the first page for convenience.
                Page page = pdfDoc.Pages[1];

                // Create a FloatingBox that covers the whole page (size can be adjusted as needed).
                FloatingBox floatingBox = new FloatingBox((float)page.PageInfo.Width, (float)page.PageInfo.Height)
                {
                    // Position the box absolutely.
                    PositioningMode = ParagraphPositioningMode.Absolute,
                    // Left offset from the page's left edge.
                    Left = 20f,
                    // Top offset from the page's top edge (YIndent is measured from bottom, so we convert).
                    Top = (float)(page.PageInfo.Height - 30),
                    // Set the background image.
                    BackgroundImage = watermarkImg
                };

                // Add the FloatingBox to the page.
                page.Paragraphs.Add(floatingBox);

                // Save the modified PDF.
                pdfDoc.Save(outputPdfPath);
            }
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPdfPath}'.");
    }
}
