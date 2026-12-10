// Add Image Seal to PDF Page Using FloatingBox
//
// Loads a PDF, creates a FloatingBox with a background image (seal.png), positions it 30 points
// from the left and top on page 4, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string sealImage = "seal.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(sealImage))
        {
            Console.Error.WriteLine($"Seal image not found: {sealImage}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Verify the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
                return;
            }

            // Access page 4
            Page page = doc.Pages[4];

            // Create a FloatingBox. Width/Height are optional – they will be adjusted by the background image.
            // Use absolute positioning and set the coordinates (30 points from left, 30 points from top).
            var box = new FloatingBox(0, 0)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 30,
                // Top is measured from the top edge of the page, so we subtract the indent from the page height.
                Top = page.PageInfo.Height - 30
            };

            // Load the background image and assign it to the FloatingBox
            using (FileStream imgStream = File.OpenRead(sealImage))
            {
                box.BackgroundImage = new Image { ImageStream = imgStream };
                // Add the FloatingBox to the page's paragraph collection (FloatingBox is a BaseParagraph)
                page.Paragraphs.Add(box);
                // imgStream is disposed after the using block, but the image data is already copied into the PDF.
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
    }
}
