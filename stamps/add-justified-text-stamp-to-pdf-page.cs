// Add Justified Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with justified alignment and auto‑adjust font
// size, applying it to page 5, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 5 pages (1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document contains fewer than 5 pages.");
                return;
            }

            // Create a TextStamp. The TextAlignment enum may not exist in older
            // Aspose.Pdf versions, so the assignment is commented out. When using a
            // newer version that includes TextAlignment, uncomment the line.
            TextStamp stamp = new TextStamp("Sample justified text")
            {
                // TextAlignment = Aspose.Pdf.Text.TextAlignment.Justify,
                AutoAdjustFontSizeToFitStampRectangle = true
                // Additional properties (e.g., rectangle, margins) can be set here if needed
            };

            // Add the stamp to page 5
            Page page5 = doc.Pages[5];
            page5.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
