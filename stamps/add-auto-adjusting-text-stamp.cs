// Add Auto‑Adjusting Text Stamp to PDF Page
//
// Shows how to load a PDF, create a TextStamp with AutoAdjustFontSizeToFitStampRectangle enabled
// and a base font size of 20, place it on the first page, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for TextState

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp with auto‑adjust enabled and a base font size of 20.
            // FontSize is set via the TextState object because TextStamp.FontSize is read‑only.
            var stamp = new TextStamp("Sample Text", new TextState("Helvetica", 20f))
            {
                AutoAdjustFontSizeToFitStampRectangle = true
                // The precision property does not exist in the current API, so it is omitted.
            };

            // Add the stamp to the first page (pages are 1‑based)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with TextStamp to '{outputPath}'.");
    }
}
