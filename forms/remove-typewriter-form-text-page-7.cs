// Remove Typewriter Form Text from Page 7
//
// Demonstrates loading a PDF, extracting all text fragments on page 7 with TextFragmentAbsorber,
// clearing their content, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;   // TextFragmentAbsorber and TextFragment live here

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
            // Ensure the document has at least 7 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document does not contain page 7.");
                return;
            }

            // Get page 7
            Page pageSeven = doc.Pages[7];

            // Absorb all text fragments on page 7
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            pageSeven.Accept(absorber);

            // Remove the text of each fragment (typewriter form text is stored as regular text)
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