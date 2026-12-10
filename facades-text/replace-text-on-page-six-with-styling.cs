// Replace Text on Page 6 with Styling
//
// Loads a PDF, finds the word "Sample" on page 6, replaces it with "Example", applies cyan bold
// styling, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragmentAbsorber that searches for the word "Sample"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Sample");

            // Restrict the search to page 6 (Aspose.Pdf uses 1‑based page indexing)
            doc.Pages[6].Accept(absorber);

            // Iterate over all found fragments on page 6
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Replace the text
                fragment.Text = "Example";

                // Apply styling: cyan color, bold, and a reasonable font size
                fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Cyan;
                fragment.TextState.FontStyle = FontStyles.Bold;
                fragment.TextState.FontSize = 12;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}