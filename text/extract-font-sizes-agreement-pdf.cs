// Extract Font Sizes of "Agreement" Text Fragments from PDF
//
// Loads a PDF, searches for all occurrences of the word "Agreement", retrieves the font size of
// each matching text fragment, and writes the sizes to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "font_sizes.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an absorber that will search for the word "Agreement"
            // Use the constructor that accepts the search phrase.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Agreement");
            absorber.TextSearchOptions = new TextSearchOptions(true); // case‑insensitive

            // Apply the absorber to all pages (pages are 1‑based)
            doc.Pages.Accept(absorber);

            // Collect the font sizes of each matching TextFragment
            List<string> lines = new List<string>();
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                double fontSize = fragment.TextState.FontSize;
                lines.Add(fontSize.ToString("F2")); // format with two decimal places
            }

            // Write the sizes to a text file, one size per line
            File.WriteAllLines(outputPath, lines);
        }

        Console.WriteLine($"Font sizes written to '{outputPath}'.");
    }
}
