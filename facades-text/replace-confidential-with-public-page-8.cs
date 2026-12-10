// Replace 'Confidential' with 'Public' on Page 8 and Apply Formatting
//
// Shows how to search for a specific word on a particular PDF page, replace it with new text, and
// apply italic magenta styling using Aspose.Pdf.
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

        // Load the PDF document
        var doc = new Document(inputPath);

        // Create an absorber for the word "Confidential"
        var absorber = new TextFragmentAbsorber("Confidential")
        {
            // In recent Aspose.Pdf versions TextFragmentAbsorber does not expose StartPage/EndPage.
            // Use the TextSearchOptions constructor that requires a boolean (search in annotations).
            TextSearchOptions = new TextSearchOptions(true)
        };

        // Apply the absorber to all pages of the document
        doc.Pages.Accept(absorber);

        // Process only fragments that are on page 8
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            // Correct property to obtain the page number is fragment.Page.Number
            if (fragment.Page.Number != 8)
                continue;

            fragment.Text = "Public"; // replacement text

            // Apply italic style, magenta colour and a 12‑pt Arial font
            fragment.TextState.Font = FontRepository.FindFont("Arial");
            fragment.TextState.FontSize = 12;
            fragment.TextState.FontStyle = FontStyles.Italic;
            fragment.TextState.ForegroundColor = Color.Magenta;
        }

        // Save the modified PDF
        doc.Save(outputPath);
        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
