// Add FloatingBox with Badge Image to PDF Page 4
//
// The example loads an existing PDF, creates a 150 × 150 FloatingBox on page 4, sets a badge.png
// image as its background, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string badgePath = "badge.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(badgePath))
        {
            Console.Error.WriteLine($"Badge image not found: {badgePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document does not contain a page 4.");
                return;
            }

            // Get page 4
            Page page = doc.Pages[4];

            // Create an Image paragraph for the badge
            Image badgeImage = new Image
            {
                File = badgePath,          // <-- corrected property name
                FixWidth = 150,
                FixHeight = 150,
                // Ensure the image respects its DPI if needed
                IsApplyResolution = true
            };

            // Create a FloatingBox of size 150x150 positioned 100 points from the left and bottom
            // For absolute positioning we set PositioningMode and use Left/Top (Top measured from the top edge)
            FloatingBox box = new FloatingBox(150, 150)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 100,
                // Top = page height - bottom offset - box height
                Top = page.PageInfo.Height - 100 - 150
            };

            // Add the badge image to the box so it appears as the background of the box
            box.Paragraphs.Add(badgeImage);

            // Add the FloatingBox to the page's paragraph collection
            page.Paragraphs.Add(box);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with FloatingBox to '{outputPath}'.");
    }
}
