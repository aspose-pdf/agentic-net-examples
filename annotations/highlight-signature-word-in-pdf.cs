// Highlight the word "Signature" in a PDF
//
// Loads a PDF, searches for the word "Signature", adds a yellow highlight annotation authored by
// Alice with 0.9 opacity, and saves the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "HighlightedSignature.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for the word "Signature" in the document
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Signature");
            doc.Pages.Accept(absorber);

            // If the word is not found, exit gracefully
            if (absorber.TextFragments.Count == 0)
            {
                Console.WriteLine("The word \"Signature\" was not found in the document.");
                return;
            }

            // Get the first occurrence of the word (collection is 0‑based)
            TextFragment fragment = absorber.TextFragments[0];
            // The page that contains the fragment
            Page page = fragment.Page; // fragment.Page.Number is also available if a numeric index is needed

            // The rectangle that bounds the found text
            Aspose.Pdf.Rectangle rect = fragment.Rectangle;

            // Create a highlight annotation over the rectangle
            HighlightAnnotation highlight = new HighlightAnnotation(page, rect)
            {
                Color   = Aspose.Pdf.Color.Yellow,
                Opacity = 0.9,
                Title   = "Alice" // author of the annotation
            };

            // Add the annotation to the page
            page.Annotations.Add(highlight);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Highlighted PDF saved to '{outputPath}'.");
    }
}
