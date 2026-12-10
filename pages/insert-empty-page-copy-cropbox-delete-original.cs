// Insert Empty Page with CropBox from Page 28 and Delete Original
//
// Demonstrates inserting a blank page at a specific index, copying the CropBox from an existing
// page, deleting the original page, and saving the PDF using Aspose.Pdf.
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
            // Capture the CropBox from the original page 28 (1‑based indexing)
            Aspose.Pdf.Rectangle sourceCropBox = doc.Pages[28].CropBox;

            // Insert a new empty page at index 6. The Insert overload creates a blank page and returns it.
            Page emptyPage = doc.Pages.Insert(6);

            // Assign the captured CropBox to the newly inserted page
            emptyPage.CropBox = sourceCropBox;

            // After insertion, the original page 28 has shifted to index 29. Delete that page.
            doc.Pages.Delete(29);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF processed and saved to '{outputPath}'.");
    }
}
