// Add Header Image to All PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, create an ImageStamp from a local image, and apply it as
// a header on every page before saving the document.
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
        const string headerImgPath = "header.png";
        const string outputPdfPath = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(headerImgPath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImgPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Create an ImageStamp from the local header image file
            ImageStamp headerStamp = new ImageStamp(headerImgPath)
            {
                // Position the stamp at the top center of each page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Top,
                // Optional margin from the top edge (points)
                TopMargin = 10,
                // Ensure the image is not placed behind page content
                Background = false
            };

            // Apply the stamp to every page individually
            foreach (Page page in pdfDoc.Pages)
            {
                page.AddStamp(headerStamp);
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Header image embedded on all pages. Saved to '{outputPdfPath}'.");
    }
}