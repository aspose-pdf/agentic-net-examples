// Change PDF Text Color to Blue
//
// Loads a PDF, iterates through each page, finds all text fragments, sets their foreground color to
// blue, and saves the modified document.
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
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Find all text fragments on the current page
                TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                page.Accept(absorber);

                // Change the foreground color of each fragment to blue
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Blue;
                }
            }

            // Save the modified PDF (same format, no special SaveOptions needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with blue text to '{outputPath}'.");
    }
}