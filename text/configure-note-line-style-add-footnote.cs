// Configure Note Line Style and Add Footnote to PDF
//
// Loads a PDF, sets a custom blue line width for the page's note line style using GraphInfo, adds a
// simple footnote via a TextFragment, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing;   // GraphInfo resides here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // -----------------------------------------------------------------
            // Configure GraphInfo with custom line width and color (blue)
            // -----------------------------------------------------------------
            GraphInfo lineStyle = new GraphInfo
            {
                LineWidth = 2.0f,                                   // custom line width (float literal)
                Color     = Aspose.Pdf.Color.FromRgb(0, 0, 1)      // blue color (cross‑platform)
            };

            // Apply the GraphInfo to the first page's NoteLineStyle
            // Aspose.Pdf uses 1‑based page indexing
            Page firstPage = doc.Pages[1];
            firstPage.NoteLineStyle = lineStyle;

            // -----------------------------------------------------------------
            // Add a footnote to the document (simple implementation using a TextFragment)
            // -----------------------------------------------------------------
            // Create a text fragment that will act as a footnote. It is added at the end
            // of the page's paragraph collection, which places it after the existing content.
            TextFragment footnoteFragment = new TextFragment("1. This is a sample footnote.");
            // Optionally adjust the appearance of the footnote (smaller font, gray color, etc.)
            footnoteFragment.TextState.FontSize = 8;
            footnoteFragment.TextState.ForegroundColor = Aspose.Pdf.Color.Gray;
            // Add the footnote to the first page
            firstPage.Paragraphs.Add(footnoteFragment);

            // -----------------------------------------------------------------
            // Save the modified PDF
            // -----------------------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
