// Add Empty Page and Reorder PDF Pages
//
// Demonstrates how to append an empty page to a PDF, save the intermediate document, then move that
// page to a specific position and save the final PDF.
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
        const string intermediatePath = "with_empty_page.pdf";
        const string finalPath = "page_moved_to_3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the original PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Add an empty page at the end of the document.
            // Pages are 1‑based; Add() appends a new page as the last page.
            Page emptyPage = doc.Pages.Add();

            // Save the intermediate PDF that contains the new empty page at the end.
            doc.Save(intermediatePath);
            Console.WriteLine($"Intermediate PDF saved to '{intermediatePath}'");

            // Move the newly added page (currently the last page) to position 3.
            // PageCollection does not have a Move method, so we insert the page at the target
            // index and then delete its original occurrence.
            int sourceIndex = doc.Pages.Count; // index of the empty page before moving (1‑based)
            int targetIndex = 3;               // desired new position (1‑based)

            // Insert the page at the target position.
            doc.Pages.Insert(targetIndex, emptyPage);

            // After insertion the original page shifts. Determine the index to delete.
            int deleteIndex = sourceIndex >= targetIndex ? sourceIndex + 1 : sourceIndex;
            doc.Pages.Delete(deleteIndex);

            // Save the final PDF where the empty page is now at index 3.
            doc.Save(finalPath);
            Console.WriteLine($"Final PDF saved to '{finalPath}'");
        }
    }
}
