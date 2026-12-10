// Highlight Phone Numbers in PDF
//
// Loads a PDF, searches for US‑style phone numbers using a regular expression, highlights each
// match with a teal annotation, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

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
        const string outputPath = "highlighted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Regular expression that matches typical US phone numbers.
            const string phonePattern = @"\b(?:\+?1[-.\s]?)?(?:\(\d{3}\)|\d{3})[-.\s]?\d{3}[-.\s]?\d{4}\b";

            // Create a TextFragmentAbsorber with the regex pattern and enable regex search via TextSearchOptions.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(phonePattern, new TextSearchOptions(true));

            // Apply the absorber to all pages.
            doc.Pages.Accept(absorber);

            // Highlight each found fragment.
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                Page page = fragment.Page;
                Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                // Create a highlight annotation for the rectangle.
                HighlightAnnotation highlight = new HighlightAnnotation(page, rect)
                {
                    // Teal colour (RGB 0,128,128). Aspose.Pdf.Color uses 0‑1 range for each component.
                    Color = Aspose.Pdf.Color.FromRgb(0, 0.5, 0.5)
                };

                page.Annotations.Add(highlight);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Phone numbers highlighted and saved to '{outputPath}'.");
    }
}
