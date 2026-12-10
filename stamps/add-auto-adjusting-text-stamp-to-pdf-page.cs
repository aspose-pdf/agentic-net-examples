// Add Auto-Adjusting Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with auto‑adjust font size enabled, applying it
// to page 3, and saving the modified document.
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
            // Verify that page 3 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Create a TextStamp with the required settings
            TextStamp stamp = new TextStamp("Sample Text")
            {
                AutoAdjustFontSizeToFitStampRectangle = true // enable auto‑adjust
                // Precision property does not exist in the current Aspose.Pdf version; it is omitted.
            };

            // Configure the text appearance via TextState
            stamp.TextState.Font = FontRepository.FindFont("Arial");
            // Optional: you can set a default font size; the auto‑adjust will resize as needed.
            stamp.TextState.FontSize = 12;

            // Add the stamp to page 3
            Page page = doc.Pages[3];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
