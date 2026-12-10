// Replace Image in PDF at Specific Index
//
// Demonstrates loading a PDF with Aspose.Pdf, locating an image on the first page, replacing the
// third image with a new TIFF file, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string replacementPath = "replacement3.tif";
        const string outputPath = "replaced3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(replacementPath))
        {
            Console.Error.WriteLine($"Replacement image not found: {replacementPath}");
            return;
        }

        try
        {
            // Load the source PDF
            using (var doc = new Document(inputPath))
            {
                // Ensure the document has at least one page
                if (doc.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The PDF contains no pages.");
                    return;
                }

                // Work with the first page (adjust if needed)
                Page page = doc.Pages[1];

                // Verify that the page contains at least three images
                if (page.Resources.Images.Count < 3)
                {
                    Console.Error.WriteLine($"Page does not contain an image at index 3. Image count: {page.Resources.Images.Count}");
                    return;
                }

                // Replace the image at index 3 (1‑based indexing) using the Replace method
                using (FileStream fs = File.OpenRead(replacementPath))
                {
                    page.Resources.Images.Replace(3, fs);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Image replaced successfully. Saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
