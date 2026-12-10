// Add Strikeout TextFragment to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, creating a TextFragment with strike‑out formatting,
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
        const string inputPath = "input.pdf";
        const string outputPath = "output_strikeout.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF; using ensures deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Create a TextFragment containing the text to be struck out
            TextFragment tf = new TextFragment("Strikethrough text");

            // Apply strikeout style – correct property name is StrikeOut (capital O)
            tf.TextState.StrikeOut = true;

            // Optional: set the position of the fragment on the page (points)
            tf.Position = new Position(100, 700);

            // Add the fragment to the page's paragraph collection
            page.Paragraphs.Add(tf);

            // Save the modified PDF (PDF is the default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with strikeout to '{outputPath}'.");
    }
}
