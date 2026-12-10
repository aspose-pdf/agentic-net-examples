// Rotate Specific Text Fragments in a PDF
//
// Shows how to load a PDF, find text fragments containing the word "Date" with
// TextFragmentAbsorber, rotate those fragments by 30 degrees, and save the modified document.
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
        const string outputPath = "rotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for all text fragments that contain the word "Date"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Date");
            // Accept the absorber on all pages
            doc.Pages.Accept(absorber);

            // Rotate each found fragment by 30 degrees (clockwise)
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // TextState is a read‑only property that returns a mutable object.
                // Modify the existing instance instead of assigning a new one.
                fragment.TextState.Rotation = 30; // degrees clockwise
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
