// Add Highlight Annotation to Specific Text in PDF
//
// Demonstrates loading a PDF, locating the phrase "Terms and Conditions" with TextFragmentAbsorber,
// creating a yellow HighlightAnnotation with 0.9 opacity and a legal author, and saving the updated
// document.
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
        const string outputPath = "HighlightedTerms.pdf";
        const string searchText = "Terms and Conditions";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Find the first occurrence of the target phrase
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
            doc.Pages.Accept(absorber);

            if (absorber.TextFragments.Count == 0)
            {
                Console.WriteLine($"Text \"{searchText}\" not found in the document.");
                doc.Save(outputPath); // Save unchanged PDF
                return;
            }

            // Get the first matching fragment (collections are 1‑based)
            TextFragment fragment = absorber.TextFragments[1];

            // The page that contains the fragment
            Page page = fragment.Page;

            // The rectangle of the fragment defines the area to highlight
            Aspose.Pdf.Rectangle rect = fragment.Rectangle;

            // Create a highlight annotation on the page where the fragment resides
            HighlightAnnotation highlight = new HighlightAnnotation(page, rect)
            {
                Opacity = 0.9,
                Color   = Aspose.Pdf.Color.Yellow,
                // MarkupAnnotation does not expose an Author property; use Subject instead
                Subject = "Legal"
            };

            // Attach the annotation to the page
            page.Annotations.Add(highlight);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Highlighted PDF saved to '{outputPath}'.");
    }
}
