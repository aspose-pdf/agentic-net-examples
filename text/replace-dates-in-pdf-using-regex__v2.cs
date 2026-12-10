// Replace Dates in PDF Using Regex with TextFragmentAbsorber
//
// Demonstrates loading a PDF, searching for date strings matching a regular expression, replacing
// them with a fixed date, and saving the updated document using Aspose.Pdf.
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
        const string replacement = "2023-01-01";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure search to use regular expressions (search in annotations enabled)
            TextSearchOptions searchOptions = new TextSearchOptions(true);

            // Find all text fragments matching the date pattern
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(@"\\d{4}-\\d{2}-\\d{2}", searchOptions);
            doc.Pages.Accept(absorber);

            // Replace each matched fragment with the desired date
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = replacement;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Dates replaced and saved to '{outputPath}'.");
    }
}
