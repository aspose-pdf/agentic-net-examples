// Replace Image on PDF Page with JPG
//
// Demonstrates loading a PDF with Aspose.Pdf, accessing a specific page, and replacing an existing
// image with a new JPG file before saving the document.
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
        const string outputPdf = "output.pdf";
        const string newImagePath = "newImage.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Image file not found: {newImagePath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Verify that page 8 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The PDF has fewer than 8 pages.");
                return;
            }

            // Access page 8
            Page page = doc.Pages[8];

            // Ensure the page contains at least one image
            if (page.Resources.Images.Count < 1)
            {
                Console.Error.WriteLine("Page 8 does not contain any images.");
                return;
            }

            // Replace the first image (index 1) on the page with the new JPG
            using (FileStream imgStream = File.OpenRead(newImagePath))
            {
                // XImageCollection.Replace replaces the image at the given 1‑based index
                page.Resources.Images.Replace(1, imgStream);
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Image replaced and saved to '{outputPdf}'.");
    }
}
