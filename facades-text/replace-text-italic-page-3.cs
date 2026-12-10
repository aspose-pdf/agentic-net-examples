// Replace Text on Page 3 and Apply Italic Formatting
//
// Demonstrates loading a PDF, searching for the phrase "Confidential" on page three, replacing it
// with "Public", and setting the new text to italic before saving the document.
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
            // Create an absorber that searches for the exact phrase "Confidential"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Confidential");

            // Apply the absorber only to page 3 (Aspose.Pdf uses 1‑based indexing)
            doc.Pages[3].Accept(absorber);

            // Iterate over all found fragments on page 3
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Replace the text
                fragment.Text = "Public";

                // Set the replacement text to italic
                fragment.TextState.FontStyle = FontStyles.Italic;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}