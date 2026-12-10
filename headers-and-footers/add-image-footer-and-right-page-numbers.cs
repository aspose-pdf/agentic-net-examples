// Add Image Footer and Right-Aligned Page Numbers to PDF
//
// The example loads an existing PDF, adds a centered image as a footer on each page, inserts a
// right‑aligned page number stamp near the bottom, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string footerImagePath = "footer.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(footerImagePath))
        {
            Console.Error.WriteLine($"Footer image not found: {footerImagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate using 1‑based page indexing (Aspose.Pdf uses 1‑based indexes)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // ----- Image footer -----
                ImageStamp imgStamp = new ImageStamp(footerImagePath)
                {
                    // Position the image at the bottom of the page
                    BottomMargin = 10,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Bottom
                    // No Scale property – ImageStamp keeps its original size by default
                };
                page.AddStamp(imgStamp);

                // ----- Page number stamp -----
                PageNumberStamp pageNumStamp = new PageNumberStamp
                {
                    // Place the page number on the right side, near the bottom
                    HorizontalAlignment = HorizontalAlignment.Right,
                    BottomMargin = 10
                    // Optional: format the number (default is just the number)
                    // Format = "Page {0} of {1}"
                };
                page.AddStamp(pageNumStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footer and page numbers to '{outputPath}'.");
    }
}
