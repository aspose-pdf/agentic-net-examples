// Highlight "Confidential" Text in PDF
//
// Loads a PDF, searches for the phrase "Confidential", applies a magenta foreground color to each
// occurrence, and saves the modified document.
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
        const string phrase     = "Confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for the specified phrase
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(phrase);
            // Optional: make the search case‑insensitive
            absorber.TextSearchOptions = new TextSearchOptions(true);
            doc.Pages.Accept(absorber);

            // Highlight each match with magenta foreground color
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Use Aspose.Pdf.Color (cross‑platform) to set magenta
                fragment.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(1, 0, 1);
            }

            // Save the modified PDF (same format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Highlighted PDF saved to '{outputPath}'.");
    }
}