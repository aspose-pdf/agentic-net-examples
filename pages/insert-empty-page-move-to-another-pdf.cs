// Insert Empty Page and Move It to Another PDF
//
// Shows how to insert a blank page at a specific index in a source PDF, transfer that page to a
// destination PDF, and save both modified files.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string sourceInputPath  = "source.pdf";
        const string destInputPath    = "destination.pdf";
        const string sourceOutputPath = "source_modified.pdf";
        const string destOutputPath   = "destination_modified.pdf";

        // Verify input files exist
        if (!File.Exists(sourceInputPath))
        {
            Console.Error.WriteLine($"Source file not found: {sourceInputPath}");
            return;
        }
        if (!File.Exists(destInputPath))
        {
            Console.Error.WriteLine($"Destination file not found: {destInputPath}");
            return;
        }

        // Load both documents inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourceInputPath))
        using (Document destDoc   = new Document(destInputPath))
        {
            // Insert an empty page at index 6 (Aspose.Pdf uses 1‑based indexing).
            // The overload without a Page argument creates a blank page automatically.
            sourceDoc.Pages.Insert(6);

            // Retrieve the newly inserted page (still at index 6)
            Page pageToMove = sourceDoc.Pages[6];

            // Add the page to the destination document (imports the page).
            destDoc.Pages.Add(pageToMove);

            // Remove the page from the source document to complete the "move".
            sourceDoc.Pages.Delete(6);

            // Save both documents
            sourceDoc.Save(sourceOutputPath);
            destDoc.Save(destOutputPath);
        }

        Console.WriteLine($"Source saved to '{sourceOutputPath}'.");
        Console.WriteLine($"Destination saved to '{destOutputPath}'.");
    }
}
