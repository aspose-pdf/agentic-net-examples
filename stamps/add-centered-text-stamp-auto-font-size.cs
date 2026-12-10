// Add Centered Text Stamp with Auto Font Size to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with centered alignment and automatic font‑size
// adjustment, applying it to the first page, and saving the result.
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
            // Create a TextStamp and configure its properties
            TextStamp stamp = new TextStamp("Sample Text")
            {
                // Center the text within the stamp rectangle
                TextAlignment = HorizontalAlignment.Center,
                // Enable automatic font size adjustment to fit the rectangle
                AutoAdjustFontSizeToFitStampRectangle = true
                // The 'Precision' property does not exist in Aspose.Pdf.TextStamp; it has been removed.
            };

            // Add the stamp to the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
