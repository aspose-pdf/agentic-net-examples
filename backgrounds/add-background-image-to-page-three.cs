// Add Background Image to Page 3 of a PDF
//
// Demonstrates how to load an existing PDF, place a background image on the third page using an
// ImageStamp, and save the modified document while leaving other pages unchanged.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string backgroundImgPath = "background.jpg";

        // Verify that all required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(backgroundImgPath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundImgPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least three pages (Aspose.Pdf uses 1‑based indexing)
            if (pdfDoc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF does not contain a third page.");
                return;
            }

            // Get dimensions of page three
            var page = pdfDoc.Pages[3];
            var pageWidth = page.PageInfo.Width;
            var pageHeight = page.PageInfo.Height;

            // Create an ImageStamp that will be used as a background image
            ImageStamp bgStamp = new ImageStamp(backgroundImgPath)
            {
                // Mark the stamp as a background so it appears behind existing content
                Background = true,
                // Stretch the image to fill the whole page
                Width = pageWidth,
                Height = pageHeight,
                XIndent = 0,
                YIndent = 0
            };

            // Add the background stamp to page three
            page.AddStamp(bgStamp);

            // Save the modified PDF; other pages remain unchanged
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Background image added to page 3. Saved as '{outputPdfPath}'.");
    }
}
