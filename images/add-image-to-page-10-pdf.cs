// Add Image to Page 10 of a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, creating an ImageStamp sized to half the page,
// placing it on page 10, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath     = "image.jpg";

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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 10 pages (Aspose.Pdf uses 1‑based indexing).
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The document does not contain a page 10.");
                return;
            }

            // Get page 10.
            Page page = doc.Pages[10];

            // Determine page dimensions.
            double pageWidth  = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;

            // Create a rectangle that is half the page width (height scaled proportionally).
            double rectWidth  = pageWidth / 2.0;
            double rectHeight = pageHeight / 2.0;

            // Use ImageStamp (core API) to place the image at an absolute position.
            ImageStamp stamp = new ImageStamp(imagePath)
            {
                Width   = rectWidth,
                Height  = rectHeight,
                // Position at the lower‑left corner of the page.
                XIndent = 0,
                YIndent = 0
            };

            // Add the stamp to the page.
            page.AddStamp(stamp);

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image added to page 10 and saved as '{outputPdfPath}'.");
    }
}
