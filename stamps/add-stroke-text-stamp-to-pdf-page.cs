// Add Stroke Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with Calibri font, size 16 and stroke rendering,
// placing it on page 2, and saving the result.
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
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a page 2.");
                return;
            }

            // Prepare the text state with the desired font, size and rendering mode
            // Use the overload that takes a font name (string) and size.
            TextState textState = new TextState("Calibri", 16);
            // Optionally assign the actual Font object if you need advanced font features.
            textState.Font = FontRepository.FindFont("Calibri");
            textState.RenderingMode = TextRenderingMode.StrokeText; // outline only

            // Create a TextStamp using the TextState
            TextStamp stamp = new TextStamp("Sample Text", textState)
            {
                // Position the stamp (adjust as needed)
                XIndent = 100,
                YIndent = 500
            };

            // Add the stamp to page 2 (pages are 1‑based)
            Page page = doc.Pages[2];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"TextStamp added and saved to '{outputPath}'.");
    }
}
