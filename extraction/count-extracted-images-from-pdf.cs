// Count Extracted Images from PDF
//
// Loads a PDF with Aspose.Pdf, iterates through each page to count embedded images, and writes the
// total count to a text file. The code also shows how to save each image if needed.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "image_count.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            int imageCount = 0;

            // Iterate over all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // XImageCollection is not a dictionary; iterate directly
                foreach (XImage img in page.Resources.Images)
                {
                    imageCount++;
                    // If you need to save each image, uncomment the following lines:
                    // string imgPath = $"image_page{i}_{imageCount}.png";
                    // img.Save(imgPath);
                }
            }

            // Write the count to a text file
            File.WriteAllText(outputTxtPath, $"Extracted image count: {imageCount}");
            Console.WriteLine($"Image count written to '{outputTxtPath}'.");
        }
    }
}