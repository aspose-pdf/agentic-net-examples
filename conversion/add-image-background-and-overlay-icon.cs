// Create PDF with Background and Overlay Image
//
// Demonstrates how to create a new PDF, add a page, place a background TIFF image with a fixed
// width, overlay a PNG icon, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string backgroundPath = "background.tif";
        const string iconPath = "icon.png";
        const string outputPath = "overlay.pdf";

        // Verify that the source images exist
        if (!File.Exists(backgroundPath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundPath}");
            return;
        }
        if (!File.Exists(iconPath))
        {
            Console.Error.WriteLine($"Icon image not found: {iconPath}");
            return;
        }

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page (1‑based indexing)
            Page page = doc.Pages.Add();

            // ----- Add background image -----
            // Use Image (paragraph) with absolute positioning via Margin and alignment
            Image bgImage = new Image
            {
                File = backgroundPath,
                FixWidth = 500,               // width in points
                IsInLineParagraph = false,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new MarginInfo { Left = 0, Top = 0 }
            };
            page.Paragraphs.Add(bgImage);

            // ----- Add overlay icon image -----
            Image iconImage = new Image
            {
                File = iconPath,
                FixWidth = 100,               // arbitrary width for the icon
                IsInLineParagraph = false,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new MarginInfo { Left = 0, Top = 0 }
            };
            page.Paragraphs.Add(iconImage);

            // Save the composed PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Overlay PDF saved to '{outputPath}'.");
    }
}
