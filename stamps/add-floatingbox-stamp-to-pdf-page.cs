// Add Image Stamp with FloatingBox to PDF Page
//
// Shows how to load a PDF, create a 200x200 FloatingBox with a background image, place it on page
// 4, and save the modified document using Aspose.Pdf.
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
        const string stampPath = "stamp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document does not contain a page 4.");
                return;
            }

            // Get page 4 (1‑based indexing)
            Page page = doc.Pages[4];

            // Create a FloatingBox of size 200x200
            FloatingBox floatingBox = new FloatingBox(200, 200)
            {
                // Position the box – lower‑left corner at (100, 500)
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 100,
                Top = 500,
                // Set a background image for the box
                BackgroundImage = new Image { File = stampPath }
            };

            // Optional: add a thin border (commented out because some versions lack the property)
            // floatingBox.BorderInfo = new BorderInfo(BorderSide.All, 1f, Color.Black);

            // Add the FloatingBox to the page's paragraph collection
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FloatingBox added and saved to '{outputPath}'.");
    }
}
