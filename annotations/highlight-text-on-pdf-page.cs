// Highlight Text on PDF Page
//
// Loads a PDF, searches for a specific word on page 2, adds a yellow highlight annotation to each
// found occurrence, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "highlighted.pdf";
        const string textToHighlight = "sample"; // text that should be highlighted

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Document does not contain a page 2.");
                return;
            }

            // Page indexing is 1‑based
            Page page = doc.Pages[2];

            // Search for the target text on page 2
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(textToHighlight);
            absorber.TextSearchOptions = new TextSearchOptions(true); // case‑insensitive
            page.Accept(absorber);

            // Add a highlight annotation for each found fragment
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // The fragment's rectangle defines the area to highlight
                HighlightAnnotation highlight = new HighlightAnnotation(page, fragment.Rectangle);
                highlight.Color = Aspose.Pdf.Color.Yellow; // cross‑platform color
                page.Annotations.Add(highlight);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Highlight annotation added and saved to '{outputPath}'.");
    }
}