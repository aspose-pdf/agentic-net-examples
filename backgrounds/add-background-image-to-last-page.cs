// Add Background Image to Last Page of PDF
//
// Demonstrates how to attach a background image to the last page of a six‑page PDF using Aspose.Pdf
// and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string backgroundPath = "background.jpg";
        const string outputPdfPath  = "output.pdf";

        // Verify input files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(backgroundPath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least six pages
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document contains fewer than six pages.");
                return;
            }

            // Aspose.Pdf uses 1‑based page indexing; get the last (6th) page
            Page lastPage = doc.Pages[6];

            // Create an ImageStamp for the background image
            ImageStamp bgStamp = new ImageStamp(backgroundPath)
            {
                Background = true, // place behind existing content
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center,
                // Resize the stamp to cover the entire page
                Width  = lastPage.PageInfo.Width,
                Height = lastPage.PageInfo.Height
            };

            // Add the stamp to the page
            lastPage.AddStamp(bgStamp);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Background image added to the last page and saved as '{outputPdfPath}'.");
    }
}