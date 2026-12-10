// Add Centered Top Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with centered horizontal and top vertical
// alignment, setting its color to navy, and applying it to page 3 before saving.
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
            // Create a TextStamp with the desired text and alignment
            TextStamp stamp = new TextStamp("Sample Text")
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Top
            };
            // Set the colour via the TextState (ForegroundColor is not a direct member of TextStamp)
            stamp.TextState.ForegroundColor = Color.Navy;

            // Ensure the document has at least three pages (1‑based indexing)
            if (doc.Pages.Count >= 3)
            {
                // Add the stamp to page 3
                doc.Pages[3].AddStamp(stamp);
            }
            else
            {
                Console.Error.WriteLine("The document does not contain a page 3.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
