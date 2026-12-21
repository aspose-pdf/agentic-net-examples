// Convert Pre‑Formatted Text File to PDF with Monospace Font
//
// Reads a plain‑text file line by line, adds each line as a separate paragraph using a monospace
// font, and saves the result as a PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.txt";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Read all lines from the pre‑formatted text file
        string[] lines = File.ReadAllLines(inputPath);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Retrieve a monospace font (Courier New) from the built‑in font repository
            Font monoFont = FontRepository.FindFont("Courier New");

            // Add each line as a separate paragraph with the monospace font
            foreach (string line in lines)
            {
                TextFragment tf = new TextFragment(line);
                tf.TextState.Font = monoFont;
                page.Paragraphs.Add(tf);
            }

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}