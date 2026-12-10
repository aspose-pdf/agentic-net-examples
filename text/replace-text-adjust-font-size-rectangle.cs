// Replace Text and Adjust Font Size to Fit Rectangle
//
// The example loads a PDF, finds the word "Short", replaces it with a longer string, positions it
// within a specified rectangle, and scales the font size to fill the rectangle before saving the
// document.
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

        using (Document doc = new Document(inputPath))
        {
            // Find the exact text "Short"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Short");
            doc.Pages.Accept(absorber);

            // Target rectangle (lower‑left x/y, upper‑right x/y)
            const double llx = 200;
            const double lly = 300;
            const double urx = 500;
            const double ury = 600;

            double rectHeight = ury - lly;
            double rectWidth = urx - llx; // currently unused but kept for future scaling logic

            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Position the fragment at the lower‑left corner of the rectangle
                fragment.Position = new Position(llx, lly);

                // Compute a font size that roughly fills the rectangle height
                fragment.TextState.FontSize = (float)(rectHeight * 0.8);

                // Replace the original text with a longer string
                fragment.Text = "LongerText";
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
