// Insert HTML Fragment into PDF
//
// Shows how to load a PDF with Aspose.Pdf, create an HtmlFragment from HTML markup, add it to a
// page's paragraph collection, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string htmlMarkup = "<p>This is <b>bold</b> and <i>italic</i> text.</p>";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Create an HtmlFragment containing the desired HTML markup
            HtmlFragment fragment = new HtmlFragment(htmlMarkup);

            // Insert the fragment into the page's paragraph collection
            page.Paragraphs.Add(fragment);

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with HTML fragment to '{outputPath}'.");
    }
}