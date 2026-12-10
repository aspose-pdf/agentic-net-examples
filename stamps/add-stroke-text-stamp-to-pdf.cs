// Add Stroke Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with Times New Roman font, size 20, and stroke
// rendering, adding it to the first page, and saving the result.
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
            // Create a TextStamp (the actual text can be adjusted as needed)
            TextStamp stamp = new TextStamp("Sample Text");

            // Configure the stamp's appearance
            stamp.TextState.Font = FontRepository.FindFont("Times New Roman"); // Times New Roman font
            stamp.TextState.FontSize = 20;                                      // Font size 20
            // Rendering mode lives on TextState.RenderingMode and uses the TextRenderingMode enum
            stamp.TextState.RenderingMode = TextRenderingMode.StrokeText;       // Stroke rendering mode

            // Add the stamp to the first page (Aspose.Pdf uses 1‑based page indexing)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
