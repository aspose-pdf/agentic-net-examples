// Add Multi-Line Text Fragment to PDF
//
// Loads an existing PDF, creates a TextFragment with newline characters to form a multi-line
// paragraph, adds it to the first page, and saves the modified document.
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

        // Load the PDF; using ensures deterministic disposal (document-disposal-with-using rule)
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            Page page = doc.Pages[1]; // first page

            // Create a TextFragment containing line‑break characters (\n) for multi‑line text
            TextFragment fragment = new TextFragment("Line one\nLine two\nLine three");
            fragment.TextState.FontSize = 12; // optional styling

            // Add the fragment to the page's paragraph collection
            page.Paragraphs.Add(fragment);

            // Save the modified PDF (PDF format does not require explicit SaveOptions)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Multi‑line PDF saved to '{outputPath}'.");
    }
}