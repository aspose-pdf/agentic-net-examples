// Remove All Images from a PDF Document
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page's image resources, delete
// every image, and save the modified document.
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
        const string outputPath = "output_no_images.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document; using ensures deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf.
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // Images collection is also 1‑based. Delete from highest index downwards.
                for (int imgIndex = page.Resources.Images.Count; imgIndex >= 1; imgIndex--)
                {
                    page.Resources.Images.Delete(imgIndex);
                }
            }

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"All images removed. Saved to '{outputPath}'.");
    }
}