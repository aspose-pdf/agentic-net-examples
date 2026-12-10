// Add Green Bold Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with fill rendering, bold style and green color,
// adding it to the first page, and saving the document.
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
            // Create a TextStamp with the required text
            TextStamp stamp = new TextStamp("Sample Text")
            {
                // Optional positioning (adjust as needed)
                XIndent = 72,
                YIndent = 720
            };

            // Configure the visual appearance via the TextState object
            stamp.TextState.RenderingMode = TextRenderingMode.FillText; // Fill glyphs
            stamp.TextState.FontStyle    = FontStyles.Bold;            // Bold style
            stamp.TextState.ForegroundColor = Color.Green;            // Green colour

            // Add the stamp to the first page (pages are 1‑based)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
