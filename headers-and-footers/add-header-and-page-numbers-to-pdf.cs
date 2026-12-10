// Add Header and Page Numbers to PDF
//
// Shows how to load a PDF, add a centered text header and a page number stamp with a specific font
// size and margins, and then save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a text header to each page
            foreach (Page page in doc.Pages)
            {
                TextStamp header = new TextStamp("Document Header")
                {
                    // Center the header horizontally
                    HorizontalAlignment = HorizontalAlignment.Center,
                    // Position it at the top of the page
                    VerticalAlignment   = VerticalAlignment.Top,
                    TopMargin           = 20,   // distance from the top edge
                    Background          = false
                };

                // FontSize is read‑only on TextStamp; set it via the TextState object
                header.TextState.FontSize = 12;

                page.AddStamp(header);
            }

            // Add a page number stamp to each page
            foreach (Page page in doc.Pages)
            {
                PageNumberStamp pageNumber = new PageNumberStamp()
                {
                    // Center the page number horizontally
                    HorizontalAlignment = HorizontalAlignment.Center,
                    // Position it at the bottom of the page
                    VerticalAlignment   = VerticalAlignment.Bottom,
                    BottomMargin        = 15,   // distance from the bottom edge
                    Background          = false
                };

                // FontSize is read‑only on PageNumberStamp; set it via the TextState object
                pageNumber.TextState.FontSize = 12;

                page.AddStamp(pageNumber);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
