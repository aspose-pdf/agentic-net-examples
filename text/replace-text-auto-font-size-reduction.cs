// Replace Text with Automatic Font Size Reduction in PDF
//
// Loads a PDF, finds all occurrences of a specific word, replaces it with new text and enables
// automatic font size reduction so the replacement fits the original rectangle, then saves the
// document.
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
        const string searchText = "Sample";
        const string replaceText = "Example";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Find all occurrences of the target text
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
            // Accept the absorber on all pages (1‑based indexing)
            doc.Pages.Accept(absorber);

            // Replace each found fragment and enable automatic font size reduction
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = replaceText;

                // Setting FontSize to 0 tells Aspose.Pdf to shrink the text
                // so it fits within the original rectangle.
                fragment.TextState.FontSize = 0;
                // No additional flag is required; the IsFontSizeReduced property does not exist.
            }

            // Save the modified PDF (PDF format is default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
