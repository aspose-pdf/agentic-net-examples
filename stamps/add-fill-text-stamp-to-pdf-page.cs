// Add Fill Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with fill rendering, setting the font to
// "Courier New" and the fill color to brown, applying it to page 3, and saving the result.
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
            // Create a TextStamp and configure its TextState
            TextStamp stamp = new TextStamp("Sample Text");
            stamp.TextState.RenderingMode = TextRenderingMode.FillText; // fill rendering
            stamp.TextState.Font = FontRepository.FindFont("Courier New"); // set font
            stamp.TextState.ForegroundColor = Color.Brown; // set fill colour

            // Page indexing in Aspose.Pdf is 1‑based; add the stamp to page 3
            if (doc.Pages.Count >= 3)
            {
                doc.Pages[3].AddStamp(stamp);
            }
            else
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
