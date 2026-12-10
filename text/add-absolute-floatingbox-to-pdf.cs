// Add an Absolutely Positioned FloatingBox to a PDF
//
// Loads an existing PDF, creates a FloatingBox with specified dimensions, positions it absolutely
// on the first page using coordinates, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Load the PDF document inside a using block for proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to work with
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // Define the rectangle that bounds the FloatingBox (coordinates: llx, lly, urx, ury)
            // Aspose.Pdf.Rectangle is used only for convenience; we will extract width/height.
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 600);

            // Width and height for the FloatingBox
            float boxWidth = (float)rect.Width;
            float boxHeight = (float)rect.Height;

            // Create the FloatingBox with width and height
            FloatingBox floatingBox = new FloatingBox(boxWidth, boxHeight)
            {
                // Position it absolutely on the page
                PositioningMode = ParagraphPositioningMode.Absolute,
                // Left is the lower‑left X coordinate
                Left = (float)rect.LLX,
                // Top is measured from the top of the page, so we subtract the upper‑right Y from page height
                Top = doc.Pages[1].PageInfo.Height - (float)rect.URY
            };

            // Add the FloatingBox to the first page's paragraphs collection
            doc.Pages[1].Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with absolute FloatingBox to '{outputPath}'.");
    }
}
