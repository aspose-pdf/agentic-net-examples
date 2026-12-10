// Highlight "Appendix" Text in PDF
//
// Loads a PDF, searches for the phrase "Appendix", applies a coral foreground color to each
// occurrence, and saves the modified document.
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
            // Search for the phrase "Appendix"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Appendix");
            doc.Pages.Accept(absorber);

            // Highlight each occurrence with coral foreground color
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Coral RGB (255,127,80) => normalized values 1.0, 0.5, 0.31
                fragment.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(1.0, 0.5, 0.31);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved highlighted PDF to '{outputPath}'.");
    }
}