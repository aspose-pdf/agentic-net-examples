// Replace First Image on PDF Page with BMP
//
// Demonstrates loading a PDF with Aspose.Pdf, replacing the first image on the first page using a
// BMP file, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string bmpPath = "newImage.bmp";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(bmpPath))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Verify that page 1 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("PDF contains no pages.");
                return;
            }

            Page page = doc.Pages[1];

            // Ensure there is at least one image on the page
            if (page.Resources.Images.Count < 1)
            {
                Console.Error.WriteLine("No images found on page 1.");
                return;
            }

            // Replace the first image (index 1 because the collection is 1‑based)
            using (FileStream bmpStream = File.OpenRead(bmpPath))
            {
                page.Resources.Images.Replace(1, bmpStream);
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Image replaced and saved to '{outputPdf}'.");
    }
}
