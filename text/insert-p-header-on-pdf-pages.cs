// Insert $P Header on Each PDF Page
//
// Loads a PDF, adds a TextFragment containing the replaceable symbol $P as a header on every page,
// and saves the modified document.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate over all pages (Aspose.Pdf uses 1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Create a TextFragment containing the replaceable symbol $P
                TextFragment headerFragment = new TextFragment("$P");
                // Optional: set visual appearance of the header
                headerFragment.TextState.FontSize = 12;
                headerFragment.TextState.Font = FontRepository.FindFont("Arial");

                // Insert the header at the beginning of the page's content
                page.Paragraphs.Insert(0, headerFragment);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with headers to '{outputPath}'.");
    }
}