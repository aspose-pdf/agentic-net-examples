// Add Header Image as FloatingBox to PDF Page
//
// The example opens an existing PDF, creates a FloatingBox with a background image (header.png),
// positions it at (10,10) on page 4, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string headerImagePath = "header.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(headerImagePath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImagePath}");
            return;
        }

        // Open the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("Document has fewer than 4 pages.");
                return;
            }

            // Load the background image – Aspose.Pdf.Image has no ctor that takes a path.
            // Use the parameter‑less ctor and assign the stream to ImageStream.
            Image bgImage;
            using (FileStream imgStream = new FileStream(headerImagePath, FileMode.Open, FileAccess.Read))
            {
                bgImage = new Image { ImageStream = imgStream };
                // Optionally set explicit size; otherwise the image keeps its native dimensions.
                // bgImage.FixWidth = 200; // example width in points
                // bgImage.FixHeight = 50; // example height in points

                // Create a FloatingBox that will hold the image as its background.
                // PositioningMode = Absolute lets us place it at exact coordinates.
                FloatingBox floatingBox = new FloatingBox
                {
                    BackgroundImage = bgImage,
                    PositioningMode = ParagraphPositioningMode.Absolute,
                    Left = 10,               // X‑indent from the left edge of the page
                    Top = 10                 // Y‑indent from the top edge of the page
                };

                // If you want the box size to match the image size, set Width/Height after the image is loaded.
                if (bgImage.FixWidth > 0) floatingBox.Width = bgImage.FixWidth;
                if (bgImage.FixHeight > 0) floatingBox.Height = bgImage.FixHeight;

                // Add the floating box to page 4.
                Page page4 = doc.Pages[4];
                page4.Paragraphs.Add(floatingBox);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
