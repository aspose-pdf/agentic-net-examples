// Add Centered Bottom Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with Arial font, centering it horizontally and
// placing it at the bottom of page 3, then saving the document.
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
        const string stampText = "Sample Text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a page 3.");
                return;
            }

            // Prepare a TextState with the desired font (Arial)
            TextState textState = new TextState
            {
                Font = FontRepository.FindFont("Arial")
            };

            // Create a TextStamp with the desired text and TextState
            TextStamp stamp = new TextStamp(stampText, textState)
            {
                // Center horizontally and place at the bottom vertically
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Bottom
            };

            // Add the stamp to page 3 (pages are 1‑based)
            Page page = doc.Pages[3];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with TextStamp to '{outputPath}'.");
    }
}
