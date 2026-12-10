// Insert Empty Page and Copy CropBox/MediaBox
//
// Loads a PDF, inserts a blank page at index 5, copies the CropBox and MediaBox from page 32 to the
// new page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source page (32) exists
            if (doc.Pages.Count < 32)
            {
                Console.Error.WriteLine("Source page 32 does not exist.");
                return;
            }

            // Keep a reference to the source page before we modify the collection
            Page sourcePage = doc.Pages[32];

            // Insert an empty page at index 5 (1‑based indexing).
            // The overload without a Page argument creates a blank page automatically.
            doc.Pages.Insert(5);

            // Retrieve the newly inserted page
            Page newPage = doc.Pages[5];

            // Assign CropBox and MediaBox from the original page 32 to the new page
            newPage.CropBox  = sourcePage.CropBox;
            newPage.MediaBox = sourcePage.MediaBox;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
