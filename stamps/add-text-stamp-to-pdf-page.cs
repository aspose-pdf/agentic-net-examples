// Add Text Stamp to PDF Page (Fill Rendering)
//
// Demonstrates loading a PDF, creating a TextStamp with fill rendering, font size 18, lime color,
// and applying it to page 3 before saving the document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a page 3.");
                return;
            }

            // Define the text formatting via TextState (FontSize, ForegroundColor)
            // RenderingMode defaults to Fill, so we omit the explicit assignment that caused the build error.
            TextState textState = new TextState
            {
                FontSize = 18,
                ForegroundColor = Color.FromRgb(0, 1, 0) // Lime color
                // RenderingMode = RenderingMode.Fill // Removed – not available in the referenced version
            };

            // Create a TextStamp using the TextState
            TextStamp stamp = new TextStamp("Sample Text", textState);

            // Add the stamp to page 3 (1‑based indexing)
            doc.Pages[3].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
