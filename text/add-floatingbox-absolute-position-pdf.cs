// Add Absolutely Positioned FloatingBox to PDF
//
// The example loads an existing PDF, creates a FloatingBox with absolute positioning, sets its left
// and top coordinates, adds a text fragment, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a text fragment to place inside the floating box
            TextFragment fragment = new TextFragment("Sample text");

            // Create a floating box with the required size (width, height)
            FloatingBox floatingBox = new FloatingBox(200, 50) // width, height in points
            {
                // Enable absolute positioning
                PositioningMode = ParagraphPositioningMode.Absolute,

                // Set the left and top coordinates (in points)
                Left = 100,
                Top = 500
            };

            // Add the text fragment to the floating box's paragraph collection
            floatingBox.Paragraphs.Add(fragment);

            // Add the floating box to the page's paragraph collection
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
