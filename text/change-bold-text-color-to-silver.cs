// Change Bold Text Color to Silver in PDF
//
// Loads a PDF, finds all bold text fragments, changes their foreground color to silver, and saves
// the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Extract all text fragments from the document
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages.Accept(absorber);

            // Iterate over each fragment and modify bold words
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // FontStyle is a flag enum; check if Bold flag is set
                if ((fragment.TextState.FontStyle & FontStyles.Bold) != 0)
                {
                    // Change the foreground color to silver (RGB 0.75,0.75,0.75)
                    fragment.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(0.75, 0.75, 0.75);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}