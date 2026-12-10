// Insert Empty Page and Transfer MediaBox from Another Page
//
// Demonstrates inserting a blank page at a specific index, copying the MediaBox from another page,
// extracting that source page, deleting it, and saving both the modified PDF and the extracted
// page.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string modifiedOutputPath = "modified.pdf";
        const string extractedPagePath = "page10_extracted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the original document
        using (Document doc = new Document(inputPath))
        {
            // -----------------------------------------------------------------
            // Step 1: Extract page 10 to a separate PDF before it is removed
            // -----------------------------------------------------------------
            using (Document extracted = new Document())
            {
                // Pages are 1‑based; copy the original page 10
                extracted.Pages.Add(doc.Pages[10]);
                extracted.Save(extractedPagePath);
            }

            // -----------------------------------------------------------------
            // Step 2: Insert an empty page at index 5 and copy its MediaBox
            // -----------------------------------------------------------------
            // Insert a blank page at position 5 (1‑based). This creates the page internally.
            doc.Pages.Insert(5);
            // Retrieve the newly inserted page.
            Page newPage = doc.Pages[5];
            // Copy the MediaBox from the original page 10 (still at index 10 before deletion).
            newPage.MediaBox = doc.Pages[10].MediaBox;

            // -----------------------------------------------------------------
            // Step 3: Delete the original page 10 (now shifted to index 11 after insertion)
            // -----------------------------------------------------------------
            doc.Pages.Delete(11);

            // -----------------------------------------------------------------
            // Step 4: Save the modified document
            // -----------------------------------------------------------------
            doc.Save(modifiedOutputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{modifiedOutputPath}'.");
        Console.WriteLine($"Extracted page saved to '{extractedPagePath}'.");
    }
}
