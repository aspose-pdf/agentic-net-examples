// Add Underlined TextFragment to PDF
//
// Shows how to load a PDF with Aspose.Pdf, create a TextFragment with underline formatting, place
// it on the first page, and save the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragment with the desired text
            TextFragment fragment = new TextFragment("Underlined text");

            // Enable underline formatting
            fragment.TextState.Underline = true;

            // Optionally set font size and color
            fragment.TextState.FontSize = 12;
            fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Position the fragment on the first page (optional)
            // fragment.Position = new Position(100, 700);

            // Add the fragment to the first page's paragraph collection
            // Aspose.Pdf uses 1‑based page indexing
            Page firstPage = doc.Pages[1];
            firstPage.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}