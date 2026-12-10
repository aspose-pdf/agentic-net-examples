// Add Blank Page and Move It to Specific Position in PDF
//
// Demonstrates how to append an empty page to a PDF, then reposition that page to a given index and
// save both the intermediate and final documents.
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
        const string addedPath = "added_page.pdf";
        const string movedPath = "moved_page.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the original PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add an empty page at the end of the document
            doc.Pages.Add();

            // Save the PDF that now contains the extra blank page at the end
            doc.Save(addedPath);

            // Move the newly added page (which is now the last page) to index 6
            // Aspose.Pdf uses 1‑based page indexing
            int sourceIndex = doc.Pages.Count; // index of the blank page just added
            int destinationIndex = 6;          // target position (must be >=1 and <= original page count)

            // Ensure the destination index is within the valid range for the original document
            if (destinationIndex < 1 || destinationIndex > sourceIndex)
            {
                Console.Error.WriteLine("Destination index out of range.");
                return;
            }

            // Retrieve the page to move
            Page pageToMove = doc.Pages[sourceIndex];

            // Insert the page at the desired position (before the target index)
            doc.Pages.Insert(destinationIndex, pageToMove);

            // After insertion the collection has one extra page; delete the original occurrence
            // If the original page was after or at the insertion point, its index has shifted by +1
            int deleteIndex = sourceIndex >= destinationIndex ? sourceIndex + 1 : sourceIndex;
            doc.Pages.Delete(deleteIndex);

            // Save the PDF after the page has been moved
            doc.Save(movedPath);
        }

        Console.WriteLine($"Saved PDF with added page: {addedPath}");
        Console.WriteLine($"Saved PDF with page moved to index 6: {movedPath}");
    }
}
