// Add Text Stamp with Auto-Adjust Font to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with automatic font size adjustment and a
// specific font, applying it to the first page, and saving the result.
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
            // Create a TextStamp with the desired settings
            TextStamp stamp = new TextStamp("Sample Text")
            {
                AutoAdjustFontSizeToFitStampRectangle = true // enable auto‑adjust
                // Precision property does not exist on TextStamp and is therefore omitted
            };

            // Set the font via TextState (Font property is not available directly on TextStamp)
            stamp.TextState.Font = FontRepository.FindFont("Times New Roman");

            // Add the stamp to the first page (Aspose.Pdf uses 1‑based indexing)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
