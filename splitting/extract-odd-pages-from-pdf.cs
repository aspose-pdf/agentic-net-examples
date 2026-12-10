// Extract Odd Pages from PDF
//
// Shows how to iterate through a PDF, select only odd‑numbered pages, and save them into a new PDF
// document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "odd_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF and create an empty target PDF
        using (Document source = new Document(inputPath))
        using (Document target = new Document())
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= source.Pages.Count; i++)
            {
                // Select only odd‑numbered pages
                if (i % 2 == 1)
                {
                    // Add a copy of the page to the target document
                    target.Pages.Add(source.Pages[i]);
                }
            }

            // Save the resulting PDF containing only odd pages
            target.Save(outputPath);
        }

        Console.WriteLine($"Odd‑page PDF saved to '{outputPath}'.");
    }
}