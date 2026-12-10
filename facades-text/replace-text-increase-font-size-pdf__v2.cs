// Replace Text and Increase Font Size in PDF
//
// Shows how to open a PDF with Aspose.Pdf, find all occurrences of a word, replace it with another
// word, and enlarge the font size before saving the edited file.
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
        Document pdf = new Document(inputPath);

        // Search for the text "Alpha"
        TextFragmentAbsorber absorber = new TextFragmentAbsorber("Alpha");
        // You can customize search options if needed, e.g., case‑sensitive:
        // absorber.TextSearchOptions = new TextSearchOptions(true);
        pdf.Pages.Accept(absorber);

        // Replace each occurrence with "Omega" and increase the font size
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            fragment.Text = "Omega";
            // Increase font size – set to 14 points (adjust as required)
            fragment.TextState.FontSize = 14;
            // Optionally keep the original font or set a specific one:
            // fragment.TextState.Font = FontRepository.FindFont("Helvetica");
        }

        // Save the edited PDF
        pdf.Save(outputPath);

        Console.WriteLine($"Edited PDF saved to '{outputPath}'.");
    }
}
