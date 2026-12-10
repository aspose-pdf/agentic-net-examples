// Replace First Image on PDF Page with JPEG
//
// Shows how to load a PDF with Aspose.Pdf, access the first page's image resources, replace the
// first image (or add one) using a JPEG file, and save the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";   // source PDF
        const string jpegPath      = "newImage.jpg"; // replacement JPEG
        const string outputPdfPath = "output.pdf";  // result PDF

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(jpegPath))
        {
            Console.Error.WriteLine($"JPEG image not found: {jpegPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            Page page = pdfDoc.Pages[1];
            XImageCollection images = page.Resources.Images;

            // Open the replacement image stream once
            using (FileStream imgStream = File.OpenRead(jpegPath))
            {
                if (images.Count > 0)
                {
                    // Replace the first image (index 1 because collections are 1‑based)
                    images.Replace(1, imgStream);
                }
                else
                {
                    // No existing images – just add the new one
                    images.Add(imgStream);
                }
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image replaced and PDF saved to '{outputPdfPath}'.");
    }
}
