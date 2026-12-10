// Replace Text in PDF Using Aspose.Pdf
//
// Shows how to load a PDF, locate the exact string "Version 1.0" with TextFragmentAbsorber, replace
// it with "Version 2.0", and save the updated document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Locate all occurrences of the exact text "Version 1.0"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Version 1.0");
            doc.Pages.Accept(absorber);

            // Replace each found fragment with the new text
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = "Version 2.0";
            }

            // No explicit rearrangement method is required – Aspose.Pdf automatically
            // updates the page layout after text replacement.

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
