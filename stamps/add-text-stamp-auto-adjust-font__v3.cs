// Add Text Stamp with Auto-Adjust Font Size to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with automatic font size adjustment, setting the
// font to Times New Roman, applying it to the first page, and saving the document.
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
            // Create a TextStamp with the desired text
            TextStamp stamp = new TextStamp("Sample Text")
            {
                // Enable automatic font size adjustment to fit the stamp rectangle
                AutoAdjustFontSizeToFitStampRectangle = true
                // The 'Precision' property is not available in the current Aspose.Pdf version and is therefore omitted.
            };

            // Set the font via the TextState of the stamp (the Font property does not exist on TextStamp directly)
            stamp.TextState.Font = FontRepository.FindFont("Times New Roman");

            // Add the stamp to the first page (Aspose.Pdf uses 1‑based page indexing)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
