// Replace Image on PDF Page with PNG
//
// Shows how to load a PDF using Aspose.Pdf, locate the third image on the first page, replace it
// with a PNG file, and save the modified document.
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
        const string outputPdfPath = "output.pdf";
        const string newImagePath = "replacement.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Replacement image not found: {newImagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (var pdfDoc = new Document(inputPdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            Page page = pdfDoc.Pages[1];

            // Ensure the page contains at least three images
            if (page.Resources.Images.Count >= 3)
            {
                // Open the PNG file as a stream
                using (FileStream imgStream = File.OpenRead(newImagePath))
                {
                    // Replace the image at index 3 (1‑based). XImageCollection is read‑only, so use Replace.
                    page.Resources.Images.Replace(3, imgStream);
                }
                Console.WriteLine("Image replaced successfully.");
            }
            else
            {
                Console.Error.WriteLine("The first page does not contain three images to replace.");
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with replaced image: {outputPdfPath}");
    }
}
