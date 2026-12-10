// Insert Empty Page with CropBox from Another Page and Delete Source
//
// Demonstrates inserting an empty page at a specific index, copying the CropBox from another page,
// removing the original page, and saving the modified PDF using Aspose.Pdf.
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
        const string outputPath = "modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // --- Step 1: Capture the CropBox from the original page 9 ---
            // Page indexing in Aspose.Pdf is 1‑based.
            Page sourcePage = doc.Pages[9];
            Aspose.Pdf.Rectangle sourceCropBox = sourcePage.CropBox;

            // --- Step 2: Insert an empty page at index 2 ---
            // Insert returns the newly created empty page.
            Page newPage = doc.Pages.Insert(2);

            // --- Step 3: Apply the captured CropBox to the new page ---
            newPage.CropBox = sourceCropBox;

            // --- Step 4: Delete the original page 9 ---
            // After insertion, the original page 9 shifts to index 10.
            doc.Pages.Delete(10);

            // --- Step 5: Save the modified document ---
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}