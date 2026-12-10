// Add Text Stamp to Specific PDF Page
//
// Shows how to load a PDF, create a TextStamp with Verdana italic font in crimson color, place it
// on page 2, and save the modified document.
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

        using (Document doc = new Document(inputPath))
        {
            // Define the text appearance via TextState
            TextState textState = new TextState
            {
                Font = FontRepository.FindFont("Verdana"),
                FontSize = 18,
                FontStyle = FontStyles.Italic,
                ForegroundColor = Color.Crimson
            };

            // Create a TextStamp with the TextState
            TextStamp stamp = new TextStamp("Sample Text", textState)
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            // Add the stamp to page 2 (Aspose.Pdf uses 1‑based page indexing)
            if (doc.Pages.Count >= 2)
            {
                doc.Pages[2].AddStamp(stamp);
            }
            else
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
