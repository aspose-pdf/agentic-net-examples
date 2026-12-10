// Add Image Stamp with Opacity to PDF Page 2
//
// This example loads a PDF, creates an ImageStamp with alternative text and 80% opacity, positions
// it at the bottom‑right of page 2, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a page 2.");
                return;
            }

            // Create an ImageStamp for the signature image
            ImageStamp stamp = new ImageStamp("signature.png")
            {
                // Set the alternative text for accessibility
                AlternativeText = "Signature image",
                // Set opacity (0.0 = fully transparent, 1.0 = fully opaque)
                Opacity = 0.8f,
                // Position the stamp at the bottom‑right corner with a 20‑point margin
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                RightMargin = 20,
                BottomMargin = 20
            };

            // Add the stamp to page 2
            Page page2 = doc.Pages[2];
            page2.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added and saved to '{outputPath}'.");
    }
}
