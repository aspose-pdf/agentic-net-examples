// Replace Text on Specific PDF Page and Increase Font Size
//
// Shows how to load a PDF, locate the string "2020" on page 4, replace it with "2021", enlarge the
// font, and save the modified document.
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
        Document pdfDocument = new Document(inputPath);

        // Search for the text "2020" on page 4
        TextFragmentAbsorber absorber = new TextFragmentAbsorber("2020");
        // Restrict the search to page 4 (pages are 1‑based)
        pdfDocument.Pages[4].Accept(absorber);

        // Replace each occurrence with "2021" and apply the larger font
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            fragment.Text = "2021";
            fragment.TextState.Font = FontRepository.FindFont("Arial");
            fragment.TextState.FontSize = 14f; // increased font size
        }

        // Save the modified PDF
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
