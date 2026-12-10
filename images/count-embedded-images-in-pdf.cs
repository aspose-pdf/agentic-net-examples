// Count Embedded Images in a PDF
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page's image resources, count all
// embedded images, and write the total count to a text file.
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
        const string outputTxtPath = "image_count.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            int totalImages = 0;

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // XImageCollection is not a dictionary; iterate directly
                foreach (XImage img in page.Resources.Images)
                {
                    totalImages++;
                }
            }

            // Write the count to a plain text file
            File.WriteAllText(outputTxtPath, totalImages.ToString());
            Console.WriteLine($"Total embedded images: {totalImages}");
            Console.WriteLine($"Count saved to: {outputTxtPath}");
        }
    }
}