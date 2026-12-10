// Remove All Images from a PDF
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, clear all image resources,
// and save the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate over all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Remove all images from the page's resources
                // XImageCollection supports Clear()
                page.Resources.Images.Clear();
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Images removed. Clean PDF saved to '{outputPath}'.");
    }
}