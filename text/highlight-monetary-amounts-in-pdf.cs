// Highlight Monetary Amounts in PDF Using Regex
//
// Loads a PDF, searches for monetary values with a regular expression, changes their text color to
// orange, and saves the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Regex pattern to match monetary amounts (e.g., $1,234.56 or 1234.56 USD)
            string pattern = @"\b\$\s?\d{1,3}(?:,\d{3})*(?:\.\d{2})?\b|\b\d{1,3}(?:,\d{3})*(?:\.\d{2})?\s?(?:USD|EUR|GBP)\b";

            // Configure a TextFragmentAbsorber to use regular expressions.
            // The constructor that accepts the pattern and a TextSearchOptions instance is the correct way.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(pattern, new TextSearchOptions(true));

            // Search the entire document
            doc.Pages.Accept(absorber);

            // Define orange color using Aspose.Pdf.Color (cross‑platform)
            Aspose.Pdf.Color orange = Aspose.Pdf.Color.FromRgb(1.0, 0.5, 0.0); // RGB = (255,128,0)

            // Change the foreground color of each matched fragment
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.TextState.ForegroundColor = orange;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
