// Highlight ISBN Numbers in PDF
//
// Loads a PDF, searches for ISBN‑10/13 patterns using a regex TextFragmentAbsorber, draws square
// annotations around each match, and saves the highlighted PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_isbn_highlighted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragmentAbsorber with a regular expression that matches ISBN‑10 or ISBN‑13 numbers
            // Example pattern: ISBN 978-3-16-148410-0 or ISBN:0-306-40615-2
            string isbnPattern = @"\bISBN[\s:]*((?:97[89][-\s]?)?\d{1,5}[-\s]?\d{1,7}[-\s]?\d{1,7}[-\s]?[0-9X])\b";
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(isbnPattern);
            absorber.TextSearchOptions = new TextSearchOptions(true); // case‑insensitive

            // Apply the absorber to all pages
            doc.Pages.Accept(absorber);

            // Iterate over each found fragment and draw a rectangle around it
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // The fragment provides its bounding rectangle in page coordinates
                Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                // Create a square annotation (visible rectangle) on the page where the fragment resides
                SquareAnnotation highlight = new SquareAnnotation(fragment.Page, rect)
                {
                    // Set a semi‑transparent yellow border to highlight the ISBN
                    Color = Aspose.Pdf.Color.Yellow,
                    InteriorColor = Aspose.Pdf.Color.FromRgb(1, 1, 0.6)
                };

                // The Border class requires the parent annotation in its constructor and cannot be set via object initializer
                highlight.Border = new Border(highlight)
                {
                    Width = 1,
                    Style = BorderStyle.Solid
                };

                // Add the annotation to the page's annotation collection
                fragment.Page.Annotations.Add(highlight);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"ISBN highlights saved to '{outputPath}'.");
    }
}
