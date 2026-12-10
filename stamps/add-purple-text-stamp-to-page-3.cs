// Add Right‑Aligned Purple Text Stamp to Page 3
//
// Demonstrates loading a PDF, creating a TextStamp with right/top alignment and a purple foreground
// color, applying it to the third page, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // Added for TextState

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

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 3 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Create a TextStamp with right/top alignment and purple foreground color
            // ForegroundColor is set via the TextState of the stamp.
            var textState = new TextState
            {
                FontSize = 12,
                ForegroundColor = Color.FromRgb(0.5, 0, 0.5) // purple
            };
            TextStamp stamp = new TextStamp("Sample Text", textState)
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Top
            };

            // Add the stamp to page 3
            Page page = doc.Pages[3];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
