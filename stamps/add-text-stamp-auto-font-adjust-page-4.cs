// Add Text Stamp with Auto Font Adjustment to PDF Page
//
// The example loads a PDF, creates a TextStamp with automatic font size adjustment enabled, sets an
// initial font size, places it on page 4, and saves the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp with the desired text
            TextStamp stamp = new TextStamp("Sample Text")
            {
                // Enable automatic font size adjustment to fit the stamp rectangle
                AutoAdjustFontSizeToFitStampRectangle = true
                // Note: The 'Precision' property does not exist in the current Aspose.Pdf API and is therefore omitted.
            };

            // Set the base font size via the TextState (FontSize is read‑only on TextStamp itself)
            stamp.TextState.FontSize = 10;

            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            // Add the stamp to page 4 (pages are 1‑based)
            doc.Pages[4].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
