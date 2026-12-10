// Replace PDF Image with TIFF using Aspose.Pdf
//
// Loads a PDF, locates the fifth image on page three, replaces it with a TIFF file, and saves the
// modified document using Aspose.Pdf.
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
        const string tiffImage = "replace.tif";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(tiffImage))
        {
            Console.Error.WriteLine($"TIFF image not found: {tiffImage}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Verify that page 3 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF contains fewer than 3 pages.");
                return;
            }

            Page page = doc.Pages[3];

            // Verify that the page has at least 5 images
            if (page.Resources.Images.Count < 5)
            {
                Console.Error.WriteLine("Page 3 contains fewer than 5 images.");
                return;
            }

            // Replace the image at index 5 with the specified TIFF file.
            // XImageCollection indexer is read‑only; use Replace(index, stream).
            using (FileStream imgStream = File.OpenRead(tiffImage))
            {
                page.Resources.Images.Replace(5, imgStream);
            }

            // Save the updated PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Image replaced and saved to '{outputPdf}'.");
    }
}
