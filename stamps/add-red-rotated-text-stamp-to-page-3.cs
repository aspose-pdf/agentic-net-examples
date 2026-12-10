// Add Red Rotated Text Stamp to PDF Page 3
//
// The example loads a PDF, creates a TextStamp with a red foreground color and a 30‑degree
// rotation, adds it to page 3, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for TextState and Color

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
            // Verify that the document has at least three pages (1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Create a TextStamp with the desired properties
            TextStamp stamp = new TextStamp("Sample Text");
            // Set the text colour via the TextState object (ForegroundColor is not a direct member of TextStamp)
            stamp.TextState.ForegroundColor = Color.Red;
            // Rotate the stamp by 30 degrees
            stamp.RotateAngle = 30f;

            // Add the stamp to page 3 (pages are 1‑based)
            Page page = doc.Pages[3];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
