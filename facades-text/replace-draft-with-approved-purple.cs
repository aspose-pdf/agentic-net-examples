// Replace 'Draft' with 'Approved' and Set Purple Color in PDF
//
// Demonstrates loading a PDF, finding all occurrences of the word "Draft" using
// TextFragmentAbsorber, replacing the text with "Approved", changing the text color to purple, and
// saving the result.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using the core API (Document).
        var doc = new Document(inputPath);

        // Create an absorber that finds every occurrence of the word "Draft".
        var absorber = new TextFragmentAbsorber("Draft");
        // We want the absorber to also capture the text fragments' formatting.
        absorber.TextSearchOptions = new TextSearchOptions(true);
        doc.Pages.Accept(absorber);

        // Iterate over all found fragments, replace the text and set the new color.
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            // Change the displayed text.
            fragment.Text = "Approved";

            // Set the text color to purple (RGB 0.5, 0, 0.5).
            fragment.TextState.ForegroundColor = Color.FromRgb(0.5, 0, 0.5);
        }

        // Save the modified PDF.
        doc.Save(outputPath);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
