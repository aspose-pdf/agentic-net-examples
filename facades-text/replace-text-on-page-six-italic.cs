// Replace Text on Page 6 with Italic Style
//
// Demonstrates how to locate the phrase "Internal Use" on page six of a PDF, replace it with
// "External Use", and apply an italic Times New Roman style using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TextFragmentAbsorber, FontRepository, FontStyles, TextSearchOptions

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

        // Load the PDF document using the high‑level Document API
        Document pdf = new Document(inputPath);

        // Search for the phrase "Internal Use" on page 6 only (case‑insensitive)
        // TextSearchOptions does not expose an IgnoreCase property; case‑insensitivity is set via the constructor.
        TextFragmentAbsorber absorber = new TextFragmentAbsorber("Internal Use");
        absorber.TextSearchOptions = new TextSearchOptions(true); // true => ignore case
        pdf.Pages[6].Accept(absorber);

        // Replace each found fragment and apply italic Times New Roman style
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            fragment.Text = "External Use";
            fragment.TextState.Font = FontRepository.FindFont("Times New Roman");
            fragment.TextState.FontStyle = FontStyles.Italic;
            // Font size is kept as original; set explicitly if needed:
            // fragment.TextState.FontSize = 12;
        }

        // Save the modified PDF
        pdf.Save(outputPath);
        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
