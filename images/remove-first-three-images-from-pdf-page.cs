// Remove First Three Images from a PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, deleting the first three images on the first page,
// and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF; using ensures deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // The Images collection (XImageCollection) is 0‑based for the Names array.
            // It does not provide RemoveAt; instead we delete by image name.
            var images = page.Resources.Images;
            int imagesToRemove = Math.Min(3, images.Count); // avoid out‑of‑range

            // Remove from highest index to lowest so that subsequent indexes stay valid
            for (int i = imagesToRemove - 1; i >= 0; i--)
            {
                string name = images.Names[i];
                // Delete by name – XImageCollection supports Delete(string)
                images.Delete(name);
            }

            // Save the modified PDF (no special SaveOptions needed for PDF)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Images removed and saved to '{outputPath}'.");
    }
}
