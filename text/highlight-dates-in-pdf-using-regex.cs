// Highlight Dates in PDF Using Regex
//
// Loads a PDF, searches for date strings with a regular expression, highlights each match in blue,
// and saves the modified document.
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
        const string outputPath = "highlighted_dates.pdf";
        const string datePattern = @"\b\d{2}/\d{2}/\d{4}\b"; // matches dates like 12/31/2023

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragmentAbsorber with a regular‑expression pattern.
            // The constructor that accepts (string pattern, TextSearchOptions) enables regex search.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(datePattern, new TextSearchOptions(true));

            // Apply the absorber to all pages
            doc.Pages.Accept(absorber);

            // Highlight each found fragment with a blue background
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.TextState.BackgroundColor = Aspose.Pdf.Color.Blue;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with highlighted dates to '{outputPath}'.");
    }
}
