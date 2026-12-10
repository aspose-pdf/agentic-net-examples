// Add Footer Text to Each PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its pages, add a text fragment as a
// footer containing the page number, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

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
        const string footerText = "Confidential - Page ";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Create a text fragment containing the footer text and page number
                TextFragment tf = new TextFragment($"{footerText}{i}");
                tf.TextState.FontSize = 9;
                tf.TextState.ForegroundColor = Aspose.Pdf.Color.Gray;

                // Position the fragment near the bottom left corner (20 points from left and bottom)
                tf.Position = new Position(20, 20);

                // Add the fragment to the page's content
                page.Paragraphs.Add(tf);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}