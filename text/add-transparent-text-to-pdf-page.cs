// Add Transparent Text to PDF Page
//
// Demonstrates loading a PDF, creating a TextFragment with semi‑transparent color using
// TextState.ForegroundColor, placing it on a page, and saving the modified document.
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
            // Choose the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Create a text fragment with the desired content
            TextFragment fragment = new TextFragment("Transparent Text");

            // Set position on the page (coordinates are in points, origin at bottom‑left)
            fragment.Position = new Position(100, 500);

            // Configure the text state: semi‑transparent black using an ARGB color
            // TextState is read‑only, modify its members instead of assigning a new instance
            fragment.TextState.FontSize = 24;
            fragment.TextState.ForegroundColor = Color.FromArgb(128, 0, 0, 0); // 50% opacity

            // Add the fragment to the page's paragraph collection
            page.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with transparent text to '{outputPath}'.");
    }
}
