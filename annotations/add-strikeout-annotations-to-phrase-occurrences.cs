// Add Strike‑Out Annotations to All Phrase Occurrences
//
// Demonstrates how to search for a specific phrase in a PDF using TextFragmentAbsorber, create a
// StrikeOutAnnotation for each found fragment, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;   // TextFragmentAbsorber and TextFragment live here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_strikeout.pdf";
        const string phrase     = "target phrase";   // phrase to search for

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for all occurrences of the phrase
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(phrase);
            doc.Pages.Accept(absorber);   // apply absorber to all pages

            // Iterate over each found text fragment and add a strike‑out annotation
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // The fragment already knows its page; use it directly
                Page page = fragment.Page; // fragment.Page returns the Page object

                // The fragment provides its bounding rectangle; use it directly
                // Fully qualify Rectangle to avoid ambiguity with System.Drawing
                Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                // Create the strike‑out annotation on the page
                StrikeOutAnnotation strike = new StrikeOutAnnotation(page, rect);

                // Add the annotation to the page's annotation collection
                page.Annotations.Add(strike);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Strike‑out annotations added and saved to '{outputPath}'.");
    }
}
