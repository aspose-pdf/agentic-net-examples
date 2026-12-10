// Delete All Images from a Specific PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, access page 5, remove every image from its resources,
// and save the modified document.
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
        const string outputPath = "output_no_images_page5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least five pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document contains fewer than 5 pages.");
                return;
            }

            // Get page 5
            Page page5 = doc.Pages[5];

            // Delete all images from page 5.
            // Iterate backwards because Delete shifts the collection indices.
            for (int i = page5.Resources.Images.Count; i >= 1; i--)
            {
                page5.Resources.Images.Delete(i);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved without images on page 5: '{outputPath}'.");
    }
}