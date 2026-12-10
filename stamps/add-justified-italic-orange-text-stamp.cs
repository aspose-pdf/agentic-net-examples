// Add Justified Italic Orange Text Stamp to PDF Page 3
//
// The example loads a PDF, creates a TextStamp with justified alignment, italic style and orange
// color, adds it to the third page, and saves the modified document.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a third page.");
                return;
            }

            // Create a TextStamp with the desired properties
            TextStamp textStamp = new TextStamp("Sample stamped text");

            // Set text styling via TextState (available on TextStamp)
            textStamp.TextState.Font = FontRepository.FindFont("Arial");
            textStamp.TextState.FontStyle = FontStyles.Italic;
            textStamp.TextState.ForegroundColor = Color.Orange;
            // Justify alignment – use HorizontalAlignment on TextState
            textStamp.TextState.HorizontalAlignment = HorizontalAlignment.Justify;

            // Add the stamp to page 3 (pages are 1‑based)
            doc.Pages[3].AddStamp(textStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
