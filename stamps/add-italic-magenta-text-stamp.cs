// Add Italic Magenta Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with italic style, 14‑point size and magenta
// color, adding it to the first page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // FontStyles, Color, TextState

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
            // Create a TextStamp with the desired appearance
            TextStamp stamp = new TextStamp("Sample Text");

            // Set font properties via the TextState object (FontSize, FontStyle, ForegroundColor)
            stamp.TextState.FontSize = 14;
            stamp.TextState.FontStyle = FontStyles.Italic;
            // Magenta color (RGB 255,0,255)
            stamp.TextState.ForegroundColor = Color.FromRgb(255, 0, 255);

            // Add the stamp to the first page (pages are 1‑based)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Text stamp added and saved to '{outputPath}'.");
    }
}
