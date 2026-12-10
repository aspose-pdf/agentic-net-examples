// Add Multiline Paragraph to PDF
//
// Loads an existing PDF, creates a TextFragment with multiple lines, adds it to the first page, and
// saves the modified document.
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
            // Get the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Build the paragraph text using line‑break characters ("\n")
            string paragraphText = "This is the first line of the paragraph.\n" +
                                   "Here is the second line.\n" +
                                   "And finally the third line.";

            // Create a TextFragment with the complete multiline text
            TextFragment paragraph = new TextFragment(paragraphText);

            // Optionally set text appearance (cross‑platform color)
            paragraph.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the multiline paragraph to the page
            page.Paragraphs.Add(paragraph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
