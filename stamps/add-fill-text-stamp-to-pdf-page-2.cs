// Add Fill Text Stamp to PDF Page 2
//
// Demonstrates loading a PDF, creating a TextStamp with fill rendering mode, setting font size and
// color, and applying it to the second page before saving the document.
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

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a second page.");
                return;
            }

            // Create a TextStamp and configure its TextState
            TextStamp stamp = new TextStamp("Sample Text")
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center
            };
            // Rendering mode – fill the text
            stamp.TextState.RenderingMode = TextRenderingMode.FillText;
            // Font size (read‑only on TextStamp, set via TextState)
            stamp.TextState.FontSize = 14;
            // Foreground (fill) colour
            stamp.TextState.ForegroundColor = Color.OliveDrab;

            // Add the stamp to page 2 (Aspose.Pdf uses 1‑based indexing)
            doc.Pages[2].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
