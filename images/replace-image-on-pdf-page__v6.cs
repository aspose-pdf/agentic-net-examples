// Replace Image on Specific PDF Page with JPEG
//
// Demonstrates loading a PDF, locating the second image on page 9, replacing it with a JPEG file,
// and saving the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";      // source PDF
        const string jpegPath = "newImage.jpg";   // replacement JPEG
        const string outputPath = "output.pdf";   // result PDF

        // Validate input files
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(jpegPath))
        {
            Console.Error.WriteLine($"JPEG not found: {jpegPath}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Verify that page 9 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document has fewer than 9 pages.");
                return;
            }

            Page page = doc.Pages[9]; // page 9

            // Verify that the page contains at least two images
            if (page.Resources.Images.Count < 2)
            {
                Console.Error.WriteLine("Page 9 does not contain a second image.");
                return;
            }

            // Replace the second image (index 2 in 1‑based terms) with the new JPEG.
            // XImageCollection is read‑only; use the Replace method which accepts a stream.
            using (FileStream imgStream = File.OpenRead(jpegPath))
            {
                // Replace uses zero‑based indexing, so index 1 corresponds to the second image.
                page.Resources.Images.Replace(1, imgStream);
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image at index 2 on page 9 replaced. Saved to '{outputPath}'.");
    }
}
