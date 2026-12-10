// Add TextFragment at Specific Position in PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, placing a plain TextFragment at given X/Y coordinates
// on the first page, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        // Coordinates where the text will be placed (in points)
        const double x = 100; // distance from the left edge
        const double y = 500; // distance from the bottom edge

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragment with the desired content
            TextFragment fragment = new TextFragment("Hello, Aspose.Pdf!");

            // Set the position of the fragment on the page
            fragment.Position = new Position(x, y);

            // Optionally customize appearance (font size, color, etc.)
            fragment.TextState.FontSize = 12;
            fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the fragment to the first page (Pages are 1‑based)
            Page page = doc.Pages[1];
            page.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Text added and saved to '{outputPath}'.");
    }
}