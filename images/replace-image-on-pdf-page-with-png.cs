// Replace Image on PDF Page with PNG
//
// Shows how to load a PDF, locate the third image on page 12, replace it with a PNG file, and save
// the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string pngPath = "replacement.png";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(pngPath))
        {
            Console.Error.WriteLine($"PNG image not found: {pngPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("PDF does not contain page 12.");
                return;
            }

            Page page = doc.Pages[12];
            var images = page.Resources.Images;

            // Ensure there are at least three images on the page
            if (images.Count < 3)
            {
                Console.Error.WriteLine("Page 12 does not contain a third image.");
                return;
            }

            // Replace the existing image at index 3 (1‑based) with the new PNG
            using (FileStream pngStream = File.OpenRead(pngPath))
            {
                images.Replace(3, pngStream);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image replaced and PDF saved to '{outputPdfPath}'.");
    }
}
