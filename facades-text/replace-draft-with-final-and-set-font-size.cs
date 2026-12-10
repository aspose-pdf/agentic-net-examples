// Replace Text and Adjust Font Size in PDF
//
// Shows how to locate the word "Draft" in a PDF, replace it with "Final", and change the font size
// to 13 points on every page using Aspose.Pdf.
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

        // Verify the source file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document pdf = new Document(inputPath);

        // Search for the exact text "Draft" on all pages.
        TextFragmentAbsorber absorber = new TextFragmentAbsorber("Draft");
        pdf.Pages.Accept(absorber);

        // Replace each occurrence with "Final" and set the font size to 13 points.
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            fragment.Text = "Final";
            fragment.TextState.FontSize = 13; // 13‑point font size
        }

        // Save the edited PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"Edited PDF saved to '{outputPath}'.");
    }
}
