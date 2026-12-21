// Create PDF with Header and Footer Images
//
// Shows how to create a new PDF, add a page, insert a header PNG and a footer JPG image, and save
// the result as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string headerPath = "header.png";
        const string footerPath = "footer.jpg";
        const string outputPath = "twoimages.pdf";

        // Verify input files exist
        if (!File.Exists(headerPath))
        {
            Console.Error.WriteLine($"Header image not found: {headerPath}");
            return;
        }
        if (!File.Exists(footerPath))
        {
            Console.Error.WriteLine($"Footer image not found: {footerPath}");
            return;
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            doc.Pages.Add();

            // Reference the first (and only) page
            Page page = doc.Pages[1];

            // Add header image
            using (FileStream headerStream = File.OpenRead(headerPath))
            {
                Image headerImg = new Image
                {
                    ImageStream = headerStream,
                    // Position at the top of the page
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Top,
                    // Scale to page width while preserving aspect ratio
                    FixWidth = page.PageInfo.Width
                };
                page.Paragraphs.Add(headerImg);
            }

            // Add footer image
            using (FileStream footerStream = File.OpenRead(footerPath))
            {
                Image footerImg = new Image
                {
                    ImageStream = footerStream,
                    // Position at the bottom of the page
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Bottom,
                    FixWidth = page.PageInfo.Width
                };
                page.Paragraphs.Add(footerImg);
            }

            // Save the PDF; Document.Save(string) always writes PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved as '{outputPath}'.");
    }
}
