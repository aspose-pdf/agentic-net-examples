// Create PDF with Fixed-Size Image Banner
//
// The example creates a new PDF document, sets a fixed page size of 120 × 180 points, places a
// bitmap image that fills the entire page, and saves the result as banner120x180.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "banner120x180.pdf";
        const string imagePath  = "banner.bmp";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // Set fixed page dimensions (points)
            page.PageInfo.Width  = 120; // points
            page.PageInfo.Height = 180; // points

            // Load the bitmap and add it to the page
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Create an Image object that references the stream directly
                Aspose.Pdf.Image pdfImg = new Aspose.Pdf.Image
                {
                    ImageStream = imgStream,
                    // Make the image fill the entire page
                    FixWidth  = page.PageInfo.Width,
                    FixHeight = page.PageInfo.Height
                };

                // Add the image to the page content
                page.Paragraphs.Add(pdfImg);
            }

            // Save the PDF; no SaveOptions needed because the target is a PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created: {outputPath}");
    }
}
