// Add Footer Image to Specific PDF Page
//
// Loads a PDF, places a footer image on page 4 using an ImageStamp with X/Y indents, and saves the
// modified document.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document does not contain a page 4.");
                return;
            }

            // Get page 4 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[4];

            // Create an ImageStamp for the footer. ImageStamp supports XIndent/YIndent.
            ImageStamp footerStamp = new ImageStamp(footerImagePath)
            {
                XIndent = 0,               // 0 points from the left edge
                YIndent = 500,             // 500 points from the bottom edge
                Width = page.PageInfo.Width // stretch to page width; height defaults to image's original height
            };

            // Add the stamp to the page
            page.AddStamp(footerStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footer stamp to '{outputPath}'.");
    }
}
