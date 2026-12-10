// Clear Text from Page 18 Using TextFragmentAbsorber
//
// Demonstrates how to load a PDF, target page 18, capture all text fragments with
// TextFragmentAbsorber, clear their content, and save the modified document.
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
            // Ensure the document has at least 18 pages
            if (doc.Pages.Count < 18)
            {
                Console.Error.WriteLine("The document has fewer than 18 pages.");
                return;
            }

            // Get page 18 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[18];

            // Use TextFragmentAbsorber to capture all text fragments on the page
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();

            // Apply the absorber to the specific page
            page.Accept(absorber);

            // Clear the text of each captured fragment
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