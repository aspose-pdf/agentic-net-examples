// Remove Text from a Specific PDF Page Using TextFragmentAbsorber
//
// Demonstrates loading a PDF, targeting page 19, extracting all text fragments with
// TextFragmentAbsorber, removing them from the page, and saving the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 19 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 19)
            {
                Console.Error.WriteLine("The document has fewer than 19 pages.");
                return;
            }

            // Get a reference to page 19
            Page page = doc.Pages[19];

            // Create a TextFragmentAbsorber to collect all text fragments on this page
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();

            // Apply the absorber to the specific page
            page.Accept(absorber);

            // Remove each captured text fragment from the page's paragraph collection
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                page.Paragraphs.Remove(fragment);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}