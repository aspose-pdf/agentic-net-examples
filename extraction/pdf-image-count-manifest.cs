// Generate PDF Image Count Manifest
//
// Loads a PDF using Aspose.Pdf, counts the images on each page, and writes a manifest text file
// that lists each page number with its image count.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string manifestPath = "manifest.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            var lines = new List<string>();

            // Pages are 1‑based in Aspose.Pdf (see page-indexing-one-based rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // XImageCollection implements ICollection, so Count gives the number of images on the page
                int imageCount = page.Resources.Images.Count;
                lines.Add($"Page {i}: {imageCount} image(s)");
            }

            // Write the manifest file
            File.WriteAllLines(manifestPath, lines);
        }

        Console.WriteLine($"Manifest written to '{manifestPath}'.");
    }
}