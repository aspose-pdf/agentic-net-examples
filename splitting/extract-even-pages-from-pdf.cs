// Extract Even Pages from PDF
//
// Demonstrates iterating through a PDF, selecting even‑numbered pages, adding them to a new
// Document, and saving the resulting PDF.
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
        const string outputPath = "even_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the source PDF and create an empty target PDF
        using (Document source = new Document(inputPath))
        using (Document target = new Document())
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 2; i <= source.Pages.Count; i += 2) // even‑numbered pages
            {
                // Add the page from the source to the target document
                target.Pages.Add(source.Pages[i]);
            }

            // Save the new PDF containing only the even pages
            target.Save(outputPath);
        }

        Console.WriteLine($"Even‑numbered pages saved to '{outputPath}'.");
    }
}