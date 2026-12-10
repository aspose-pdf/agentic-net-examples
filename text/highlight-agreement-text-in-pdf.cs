// Highlight "Agreement" Text in PDF
//
// Shows how to load a PDF, search for the phrase "Agreement", apply an orange foreground color to
// each match, and save the modified document.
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
        const string outputPath = "highlighted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for the phrase "Agreement"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Agreement");
            // Apply the absorber to all pages
            doc.Pages.Accept(absorber);

            // Highlight each found fragment with orange foreground color
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Use Aspose.Pdf.Color (cross‑platform) – orange RGB (1.0, 0.647, 0.0)
                fragment.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(1.0, 0.647, 0.0);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Highlighted PDF saved to '{outputPath}'.");
    }
}