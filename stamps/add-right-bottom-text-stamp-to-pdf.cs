// Add Right-Bottom Text Stamp to PDF Page
//
// Loads a PDF, creates a TextStamp with right horizontal and bottom vertical alignment and a
// 24‑point font, adds it to the first page, and saves the result.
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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp with the required properties
            TextStamp stamp = new TextStamp("Sample Text")
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom
            };
            // FontSize is read‑only on TextStamp; set it via the TextState object
            stamp.TextState.FontSize = 24;

            // Pages are 1‑based; add the stamp to the first page
            doc.Pages[1].AddStamp(stamp);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
