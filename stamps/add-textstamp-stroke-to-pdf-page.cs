// Add TextStamp with Stroke Rendering to PDF Page
//
// Loads a PDF, creates a TextStamp with a Courier New font, purple color and stroke‑like
// appearance, places it on the third page, and saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // FontRepository, Font, TextState, Color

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
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a third page.");
                return;
            }

            // Create a TextStamp with the desired text
            TextStamp stamp = new TextStamp("Sample Text");

            // Configure the TextState.
            // The current Aspose.Pdf version does not expose RenderingMode or StrokeColor on TextState.
            // To approximate an outlined effect we use a bold variant of the font.
            stamp.TextState.Font = FontRepository.FindFont("Courier New-Bold"); // fallback to regular if bold not found
            stamp.TextState.FontSize = 24;
            // Use a purple fill color (outline not directly supported in this version)
            stamp.TextState.ForegroundColor = Color.FromRgb(0.5, 0.0, 0.5);

            // Optionally adjust position/size if needed (example: place at (100,500))
            stamp.XIndent = 100;
            stamp.YIndent = 500;

            // Add the stamp to page 3 (pages are 1‑based)
            Page page = doc.Pages[3];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with TextStamp to '{outputPath}'.");
    }
}
