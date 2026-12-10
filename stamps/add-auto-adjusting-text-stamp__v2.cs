// Add Auto‑Adjusting Text Stamp to PDF Page
//
// Shows how to load a PDF, create a TextStamp with AutoAdjustFontSizeToFitStampRectangle enabled
// (precision 0.4, font size 22), place it on the first page, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a text stamp with the desired properties
            TextStamp stamp = new TextStamp("Sample Stamp")
            {
                AutoAdjustFontSizeToFitStampRectangle = true, // enable auto‑adjust
                AutoAdjustFontSizePrecision = 0.4f           // precision value
                // Position and size can be set via stamp.Rectangle if needed
            };
            // FontSize is set via the TextState object (FontSize property is read‑only on TextStamp)
            stamp.TextState.FontSize = 22f;

            // Pages are 1‑based; add the stamp to the first page
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}