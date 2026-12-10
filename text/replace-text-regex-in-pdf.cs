// Replace Text Matching Regex in PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, searching for whole‑word occurrences of "ABC" using a
// regular expression, replacing each match with "XYZ", and saving the modified document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragmentAbsorber that uses a regular‑expression search for "\bABC\b"
            // The constructor (pattern, TextSearchOptions) enables regex mode.
            var searchOptions = new TextSearchOptions(true); // RegEx = true
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(@"\bABC\b", searchOptions);

            // Apply the absorber to all pages
            doc.Pages.Accept(absorber);

            // Replace each found fragment with "XYZ"
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = "XYZ";
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Text replacement completed. Saved to '{outputPath}'.");
    }
}
