// Add Justified Stroke Text Stamp to Page 3
//
// Loads a PDF, creates a TextStamp with justified alignment, stroke rendering mode and orange
// stroke color, adds it to the third page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for HorizontalAlignment, TextRenderingMode, Color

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
            TextStamp stamp = new TextStamp("Sample Text")
            {
                // Align the text as justified (HorizontalAlignment enum)
                TextAlignment = HorizontalAlignment.Justify
            };

            // Set rendering mode and stroke colour via the TextState object
            stamp.TextState.RenderingMode = TextRenderingMode.StrokeText;
            stamp.TextState.StrokingColor = Color.Orange;

            // Add the stamp to page 3
            Page page = doc.Pages[3];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
