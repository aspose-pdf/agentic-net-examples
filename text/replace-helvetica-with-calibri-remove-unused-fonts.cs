// Replace Helvetica with Calibri and Remove Unused Fonts in PDF
//
// The example loads a PDF, replaces all Helvetica font occurrences with Calibri using
// TextFragmentAbsorber and TextEditOptions, and automatically removes any fonts that become unused
// before saving.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragmentAbsorber with the option to remove unused fonts after replacement
            var absorber = new TextFragmentAbsorber(
                new TextEditOptions(TextEditOptions.FontReplace.RemoveUnusedFonts));
            doc.Pages.Accept(absorber);

            // Get the target font (Calibri) from the repository
            Font calibri = FontRepository.FindFont("Calibri");

            int replaced = 0;
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Compare the current font name (spaces are stripped in PDF font names)
                string currentFont = fragment.TextState.Font.FontName.Replace(" ", "");
                if (currentFont.Equals("Helvetica", StringComparison.OrdinalIgnoreCase))
                {
                    fragment.TextState.Font = calibri;
                    replaced++;
                }
            }

            // Save the modified PDF; unused fonts are removed automatically by the option above
            doc.Save(outputPath);
            Console.WriteLine($"Font replacement completed. {replaced} fragment(s) updated. Saved to '{outputPath}'.");
        }
    }
}
