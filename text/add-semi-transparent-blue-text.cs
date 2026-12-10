// Add Semi‑Transparent Blue Text to PDF
//
// Demonstrates loading a PDF, creating a TextFragment with a semi‑transparent blue fill color,
// positioning it on a page, and saving the modified document.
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
            TextFragment fragment = new TextFragment("Sample semi‑transparent blue text");

            // Configure the text appearance
            // Use ForegroundColor with alpha to achieve semi‑transparent blue
            fragment.TextState.ForegroundColor = Color.FromArgb(128, 0, 0, 255); // 50 % opacity blue
            fragment.TextState.FontSize = 12; // optional size

            // Position the fragment on the first page (optional)
            fragment.Position = new Position(100, 700);

            // Add the fragment to the page's paragraph collection
            doc.Pages[1].Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
