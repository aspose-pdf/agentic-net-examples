// Highlight Email Addresses in PDF
//
// Loads a PDF, searches for email addresses using a regular expression, highlights each found
// address with a lime background, and saves the modified PDF.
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
        const string outputPath = "highlighted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Regular expression for e‑mail addresses (case‑insensitive)
            // The "(?i)" inline option makes the pattern case‑insensitive.
            const string emailPattern = @"(?i)\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b";

            // TextSearchOptions constructor takes a flag indicating whether to search in annotations.
            // No RegEx or CaseSensitive properties exist in recent Aspose.Pdf versions; the pattern is
            // treated as a regular expression directly.
            TextSearchOptions searchOpts = new TextSearchOptions(true);

            // Absorb all text fragments that match the e‑mail pattern
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(emailPattern, searchOpts);
            doc.Pages.Accept(absorber);

            // Highlight each found fragment with lime background
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Lime color (RGB 0,255,0)
                fragment.TextState.BackgroundColor = Color.FromRgb(0, 255, 0);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Email addresses highlighted and saved to '{outputPath}'.");
    }
}
