// Clear Typewriter Form Text on Page 23
//
// Demonstrates loading a PDF, locating page 23, extracting all text fragments with
// TextFragmentAbsorber, clearing their content, and saving the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 23 exists (pages are 1‑based)
            if (doc.Pages.Count < 23)
            {
                Console.Error.WriteLine("The document has fewer than 23 pages.");
                return;
            }

            // Get page 23
            Page page = doc.Pages[23];

            // Extract all text fragments on the page
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            page.Accept(absorber);

            // Clear the text of each fragment (typewriter form content)
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = string.Empty;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}