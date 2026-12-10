// Insert Empty Page and Copy MediaBox from Another PDF
//
// Demonstrates inserting a blank page at a specific index in a target PDF, copying the MediaBox
// dimensions from a page in a source PDF, deleting the original source page, and saving both
// modified documents.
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
        const string targetPath = "target.pdf";
        const string sourceOut = "source_modified.pdf";
        const string targetOut = "target_modified.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(targetPath))
        {
            Console.Error.WriteLine("Required input files not found.");
            return;
        }

        // Load both PDFs; each Document is wrapped in a using block for deterministic disposal.
        using (Document sourceDoc = new Document(sourcePath))
        using (Document targetDoc = new Document(targetPath))
        {
            // Verify that page 18 exists in the source document (Aspose.Pdf uses 1‑based indexing).
            if (sourceDoc.Pages.Count < 18)
            {
                Console.Error.WriteLine("Source PDF does not contain page 18.");
                return;
            }

            // Retrieve the MediaBox rectangle from source page 18.
            Page sourcePage18 = sourceDoc.Pages[18];
            var mediaBox = new Rectangle(
                sourcePage18.MediaBox.LLX,
                sourcePage18.MediaBox.LLY,
                sourcePage18.MediaBox.URX,
                sourcePage18.MediaBox.URY);

            // Insert a new empty page at index 3 in the target document.
            // The overload without a Page argument creates a blank page and returns it.
            Page newPage = targetDoc.Pages.Insert(3);
            newPage.MediaBox = mediaBox;

            // Delete the original page 18 from the source document.
            sourceDoc.Pages.Delete(18);

            // Save the modified PDFs.
            targetDoc.Save(targetOut);   // saves the target with the new page
            sourceDoc.Save(sourceOut);   // saves the source after page removal
        }

        Console.WriteLine("Insertion, MediaBox copy, and deletion completed successfully.");
    }
}
