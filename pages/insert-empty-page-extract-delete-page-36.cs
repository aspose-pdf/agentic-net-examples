// Insert Empty Page and Extract/Delete Specific Page in PDF
//
// Demonstrates extracting page 36 to a separate PDF, inserting an empty page at the beginning,
// copying the MediaBox from the original page to the new page, deleting the original page, and
// saving both PDFs.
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
        const string extractedPath = "page36_extracted.pdf";
        const string modifiedPath = "modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF once
        using (Document srcDoc = new Document(inputPath))
        {
            // -----------------------------------------------------------------
            // 1. Extract page 36 to a separate PDF (will be saved later)
            // -----------------------------------------------------------------
            // Use Pages.Add to copy the page into a new document.
            using (Document page36Doc = new Document())
            {
                page36Doc.Pages.Add(srcDoc.Pages[36]); // copy page 36 as the first page of the new doc
                page36Doc.Save(extractedPath); // Save the extracted page
            }

            // -----------------------------------------------------------------
            // 2. Insert an empty page at index 1 (pages are 1‑based)
            // -----------------------------------------------------------------
            Page newPage = srcDoc.Pages.Insert(1); // returns the newly created empty page

            // -----------------------------------------------------------------
            // 3. Copy MediaBox from the original page 36 to the new page
            // -----------------------------------------------------------------
            // At this point page 36 still exists in srcDoc.
            Page sourcePage = srcDoc.Pages[36];
            newPage.MediaBox = sourcePage.MediaBox; // MediaBox is a Rectangle; assignment clones internally

            // -----------------------------------------------------------------
            // 4. Delete the original page 36 (now that its MediaBox has been copied)
            // -----------------------------------------------------------------
            srcDoc.Pages.Delete(36);

            // -----------------------------------------------------------------
            // 5. Save the modified PDF
            // -----------------------------------------------------------------
            srcDoc.Save(modifiedPath);
        }

        Console.WriteLine($"Extracted page saved to '{extractedPath}'.");
        Console.WriteLine($"Modified PDF saved to '{modifiedPath}'.");
    }
}
