// Replace and Reposition Text in a PDF
//
// Demonstrates loading a PDF, finding a specific text string, replacing it, moving it to a new
// position, and saving the updated document using Aspose.Pdf.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Find all occurrences of the target text
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("LongTextExample");
            doc.Pages.Accept(absorber);

            // Replace each found fragment and reposition it
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Replace the text
                fragment.Text = "ReplacedText";

                // Set the lower‑left position of the fragment (150,200)
                fragment.Position = new Position(150, 200);

                // The Rectangle property is read‑only; to approximate a resize you can adjust the font size.
                // Choose a font size that fits within the desired rectangle (150,200,350,400).
                fragment.TextState.FontSize = 12; // example value – adjust as needed
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
