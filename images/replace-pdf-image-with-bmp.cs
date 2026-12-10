// Replace PDF Image with BMP using Aspose.Pdf
//
// Demonstrates loading a PDF, locating the third image on the second page, replacing it with a BMP
// file, and saving the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string newBmpPath    = "replacement.bmp";

        // Validate input files
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(newBmpPath))
        {
            Console.Error.WriteLine($"BMP image not found: {newBmpPath}");
            return;
        }

        // Load the PDF, replace the image, and save
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based indexing for pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
                return;
            }

            Page page = doc.Pages[2]; // second page (1‑based)

            // XImageCollection is zero‑based; index 2 corresponds to the 3rd image
            if (page.Resources.Images.Count < 3)
            {
                Console.Error.WriteLine("Page 2 contains fewer than 3 images.");
                return;
            }

            // Replace the third image (index 2) with the BMP file.
            // XImage objects are read‑only; use the Replace method of XImageCollection.
            using (FileStream bmpStream = File.OpenRead(newBmpPath))
            {
                page.Resources.Images.Replace(2, bmpStream);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPdfPath}'.");
    }
}
