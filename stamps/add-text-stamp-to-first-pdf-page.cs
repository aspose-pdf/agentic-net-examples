// Add Text Stamp to First PDF Page
//
// Shows how to load a PDF, create a TextStamp with the "Courier New" font, size 14, fill rendering
// mode, place it on the first page, and save the modified document.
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

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp
            TextStamp stamp = new TextStamp("Sample Text");

            // Configure its TextState (TextState is read‑only, so modify the returned instance)
            stamp.TextState.Font = FontRepository.FindFont("Courier New");
            stamp.TextState.FontSize = 14;
            stamp.TextState.RenderingMode = TextRenderingMode.FillText;

            // Add the stamp to the first page (Aspose.Pdf uses 1‑based indexing)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved stamped PDF to '{outputPath}'.");
    }
}
