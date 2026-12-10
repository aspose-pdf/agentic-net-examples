// Replace Text and Set Font Size in PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, finding up to four occurrences of a specific phrase,
// replacing it with new text, adjusting the font size to 11 points, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document pdf = new Document(inputPath);

        // Define the text to search for and its replacement.
        const string searchText = "Internal Use";
        const string replaceText = "External Use";

        // Find all occurrences of the search text.
        TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
        pdf.Pages.Accept(absorber);

        int replaced = 0;
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            // Replace the text.
            fragment.Text = replaceText;

            // Set the font size of the newly inserted text to 11 points.
            fragment.TextState.FontSize = 11;

            replaced++;
            // Stop after four replacements (if more exist).
            if (replaced >= 4)
                break;
        }

        // Save the modified PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"Replaced {replaced} occurrence(s) and saved to '{outputPath}'.");
    }
}
