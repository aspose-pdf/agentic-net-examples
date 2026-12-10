// Replace Times New Roman with Arial and Remove Unused Fonts
//
// Loads a PDF, replaces all occurrences of the Times New Roman font with Arial using a
// TextFragmentAbsorber, and automatically removes any fonts that become unused.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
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
            // Absorb all text fragments with the option to remove unused fonts after editing
            var absorber = new TextFragmentAbsorber(new TextEditOptions(TextEditOptions.FontReplace.RemoveUnusedFonts));
            doc.Pages.Accept(absorber);

            // Font to replace with
            Font arial = FontRepository.FindFont("Arial");
            int replacedCount = 0;

            // Replace every fragment that currently uses Times New Roman
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Font names in PDF may appear without spaces; compare in a tolerant way
                string current = fragment.TextState.Font?.FontName?.Replace(" ", "").ToLowerInvariant();
                if (!string.IsNullOrEmpty(current) && current.Contains("timesnewroman"))
                {
                    fragment.TextState.Font = arial;
                    replacedCount++;
                }
            }

            Console.WriteLine($"Replaced font in {replacedCount} text fragments.");

            // Save the modified PDF – unused fonts have already been removed by the TextEditOptions
            doc.Save(outputPath);
        }

        Console.WriteLine($"Font replacement completed. Saved to '{outputPath}'.");
    }
}
