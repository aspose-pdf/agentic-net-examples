// Highlight Email Addresses in PDF Using Regex
//
// Loads a PDF, searches for email patterns with a regular expression, highlights each match, and
// saves the modified document.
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
        const string outputPath = "highlighted_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure search options to enable regular‑expression matching
            const string emailPattern = @"\b[\w\.-]+@[\w\.-]+\.\w{2,}\b";
            TextSearchOptions searchOptions = new TextSearchOptions(true); // true => RegEx mode

            // Create a TextFragmentAbsorber that uses the regex pattern
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(emailPattern, searchOptions);

            // Apply the absorber to all pages
            doc.Pages.Accept(absorber);

            // Highlight each found fragment
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.TextState.BackgroundColor = Color.Yellow;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Highlighted PDF saved to '{outputPath}'.");
    }
}
