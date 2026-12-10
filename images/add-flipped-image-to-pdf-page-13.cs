// Add Horizontally Flipped Image to PDF Page 13
//
// Shows how to load a PDF, create an ImageStamp, flip it horizontally using ZoomX, place it on page
// 13, and save the modified document with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // ImageStamp resides here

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Ensure the document has at least 13 pages
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine("The PDF contains fewer than 13 pages.");
                return;
            }

            // Get page 13 (Aspose.Pdf uses 1‑based indexing)
            Page page13 = doc.Pages[13];

            // Create an ImageStamp for the image to be placed
            ImageStamp imgStamp = new ImageStamp(imagePath)
            {
                Width = 200,
                Height = 150,
                Background = false // place over existing content
            };

            // Flip the image horizontally by using a negative X‑scale (ZoomX)
            imgStamp.ZoomX = -1; // horizontal flip

            // Position the flipped image so it stays inside the page bounds.
            double pageWidth = page13.PageInfo.Width;
            imgStamp.XIndent = pageWidth - imgStamp.Width; // align right edge after flip
            imgStamp.YIndent = 0; // distance from bottom of the page (adjust as needed)

            // Add the stamp to page 13
            page13.AddStamp(imgStamp);

            // Save the modified PDF (default PDF format)
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Image added to page 13 and saved as '{outputPdf}'.");
    }
}
