// Replace Specific Images on a PDF Page with JPEGs
//
// Demonstrates loading a PDF, locating images on a specific page, and replacing selected images by
// index with external JPEG files before saving the document.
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

        // JPEG files that will replace the images at indexes 0, 2 and 4 on page 2
        string[] replacementImages = { "image0.jpg", "image2.jpg", "image4.jpg" };
        // Corresponding zero‑based image indexes on the page
        int[] imageIndexes = { 0, 2, 4 };

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a second page.");
                return;
            }

            Page page = doc.Pages[2];

            // Ensure the page actually contains images
            if (page.Resources.Images.Count == 0)
            {
                Console.WriteLine("No images found on page 2.");
            }
            else
            {
                // Replace each target image
                for (int i = 0; i < imageIndexes.Length; i++)
                {
                    int zeroBasedIdx = imageIndexes[i];
                    string jpegPath = replacementImages[i];

                    if (!File.Exists(jpegPath))
                    {
                        Console.Error.WriteLine($"Replacement image not found: {jpegPath}");
                        continue; // skip this replacement
                    }

                    // Verify the index is within the current collection bounds (zero‑based check)
                    if (zeroBasedIdx < 0 || zeroBasedIdx >= page.Resources.Images.Count)
                    {
                        Console.Error.WriteLine($"Image index {zeroBasedIdx} is out of range on page 2.");
                        continue;
                    }

                    // XImageCollection is 1‑based, so add 1 to the zero‑based index
                    int oneBasedIdx = zeroBasedIdx + 1;

                    // Replace the existing image at the specified position with the new JPEG
                    using (FileStream imgStream = File.OpenRead(jpegPath))
                    {
                        page.Resources.Images.Replace(oneBasedIdx, imgStream);
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with replaced images to '{outputPdfPath}'.");
    }
}
