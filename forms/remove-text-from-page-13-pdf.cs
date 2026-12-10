// Remove Text from Page 13 Using TextFragmentAbsorber
//
// Demonstrates loading a PDF, extracting all text fragments on page 13 with TextFragmentAbsorber,
// clearing their content, and saving the modified document.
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
            // Ensure the document has at least 13 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count >= 13)
            {
                Page page13 = doc.Pages[13];

                // Absorb all text fragments on page 13
                TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                page13.Accept(absorber);

                // Clear the text of each fragment (typewriter form fields are represented as text fragments)
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    fragment.Text = string.Empty;
                }
            }
            else
            {
                Console.WriteLine("The document has fewer than 13 pages; no changes applied.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}