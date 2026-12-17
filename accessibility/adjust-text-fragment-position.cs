// Adjust Text Fragment Position in PDF
//
// Loads a PDF, finds the first TextFragment on the first page, changes its visual coordinates, and
// saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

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
            // Ensure the document has at least one page
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("Document contains no pages.");
                return;
            }

            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Find the first TextFragment on the page
            TextFragment textFragment = null;
            foreach (var element in page.Paragraphs)
            {
                if (element is TextFragment tf)
                {
                    textFragment = tf;
                    break;
                }
            }

            if (textFragment == null)
            {
                Console.Error.WriteLine("No TextFragment found on the first page.");
                return;
            }

            // Adjust the visual position of the text fragment.
            // Position expects Aspose.Pdf.Text.Position, not Aspose.Pdf.Point.
            // Example: move the text to coordinates (100, 700) on the page.
            textFragment.Position = new Position(100, 700);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated text position to '{outputPath}'.");
    }
}