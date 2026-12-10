// Move Page Between PDFs and Reorder
//
// Demonstrates how to move a specific page from a source PDF to a destination PDF using Aspose.Pdf,
// then reposition that page within the destination document and save both modified files.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string destPath   = "destination.pdf";
        const string sourceOut  = "source_modified.pdf";
        const string destOut    = "destination_modified.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination file not found.");
            return;
        }

        // Load both documents inside nested using blocks for deterministic disposal.
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // ----- 1. Move page 4 from source to destination -----
            // Get a reference to the page we want to move (1‑based index).
            Page pageToMove = sourceDoc.Pages[4];

            // Add (copy) the page to the destination document – it will be appended at the end.
            destDoc.Pages.Add(pageToMove);

            // Remove the original page from the source document.
            sourceDoc.Pages.Delete(4);

            // ----- 2. Reorder pages in the destination -----
            // The page we just added is now the last page.
            int originalIndex = destDoc.Pages.Count; // last page (1‑based)
            int targetIndex   = 1;                    // desired new position (first page)

            // Insert the page before the target position.
            Page pageForReorder = destDoc.Pages[originalIndex];
            destDoc.Pages.Insert(targetIndex, pageForReorder);

            // Delete the page's original occurrence.
            // Because we inserted before a lower index, the original page shifted one position forward.
            int deleteIndex = originalIndex >= targetIndex ? originalIndex + 1 : originalIndex;
            destDoc.Pages.Delete(deleteIndex);

            // ----- 3. Save the modified documents -----
            sourceDoc.Save(sourceOut); // source now missing page 4
            destDoc.Save(destOut);     // destination with the moved page at position 1
        }

        Console.WriteLine($"Modified PDFs saved as '{sourceOut}' and '{destOut}'.");
    }
}
