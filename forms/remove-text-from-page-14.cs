// Remove All Text from Page 14 of a PDF
//
// Demonstrates loading a PDF, extracting all text fragments on page 14 with TextFragmentAbsorber,
// removing them, and saving the modified document.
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

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 14 pages (1‑based indexing)
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("Document has fewer than 14 pages.");
                return;
            }

            // Get page 14
            Page page = doc.Pages[14];

            // Collect all text fragments on the page
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            page.Accept(absorber);

            // Remove each fragment from the page's content
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                page.Paragraphs.Remove(fragment);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}