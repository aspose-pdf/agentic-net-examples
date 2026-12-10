// Add FloatingBox with Background Image to PDF Page
//
// Demonstrates how to load a PDF, create a FloatingBox with a background image, position it on page
// 3, and save the modified document.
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
        const string imagePath = "header_small.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Background image not found: {imagePath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF does not contain a page 3.");
                return;
            }

            Page page = doc.Pages[3];

            // Create a FloatingBox with the required size (width, height)
            FloatingBox box = new FloatingBox(180, 250);

            // Position the box at the lower‑left corner of the page using absolute positioning
            box.PositioningMode = ParagraphPositioningMode.Absolute;
            box.Left = 0;   // X coordinate from the left edge
            box.Top = 0;    // Y coordinate from the bottom edge (0 places it at the page origin)

            // Assign the background image
            box.BackgroundImage = new Image { File = imagePath };

            // Add the FloatingBox to the page's content flow
            page.Paragraphs.Add(box);

            doc.Save(outputPath);
        }

        Console.WriteLine($"FloatingBox added and saved to '{outputPath}'.");
    }
}
