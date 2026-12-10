// Add Bold Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with bold font and size 16, adding it to the
// first page, and saving the document.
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

        // Load the PDF document inside a using block for proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp with the desired properties
            TextStamp stamp = new TextStamp("Sample Text")
            {
                // The TextAlignment enum is not available in older Aspose.Pdf versions.
                // If you upgrade to a version that includes Aspose.Pdf.Text.TextAlignment,
                // uncomment the line below to align the text to the right.
                // TextAlignment = Aspose.Pdf.Text.TextAlignment.Right
            };

            // Formatting must be applied via the TextState object
            stamp.TextState.FontSize = 16;
            stamp.TextState.FontStyle = FontStyles.Bold;

            // Add the stamp to the first page (pages are 1‑based)
            Page page = doc.Pages[1];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with TextStamp to '{outputPath}'.");
    }
}
