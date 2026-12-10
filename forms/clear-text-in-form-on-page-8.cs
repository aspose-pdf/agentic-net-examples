// Clear Text in Form Fields on a Specific PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, using TextFragmentAbsorber to capture all text
// fragments on page 8, clearing their text, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_cleared.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 8 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document does not contain page 8.");
                return;
            }

            // Get page 8
            Page page = doc.Pages[8];

            // Create a TextFragmentAbsorber to capture all text fragments on the page
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();

            // Apply the absorber to the page
            page.Accept(absorber);

            // Iterate over each captured fragment and clear its text
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = string.Empty;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}