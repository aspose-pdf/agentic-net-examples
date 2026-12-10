// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to insert pages 3‑7 from a source PDF into a target PDF at page 93 using Aspose.Pdf's
// Document and Pages collection.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "updated.pdf";

        // Verify that the input files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the PDFs using the Document class (PdfFileEditor does not provide InsertPage in recent versions)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 3‑7 from source.pdf into target.pdf at page 93.
        // Insert in reverse order so the original order (3,4,5,6,7) is preserved.
        for (int srcPage = 7; srcPage >= 3; srcPage--)
        {
            // Pages collection is 1‑based. Insert before page 93 each time.
            targetDoc.Pages.Insert(93, sourceDoc.Pages[srcPage]);
        }

        // Save the result to a new file.
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages 3‑7 from '{sourcePath}' into '{outputPath}' at position 93.");
    }
}
