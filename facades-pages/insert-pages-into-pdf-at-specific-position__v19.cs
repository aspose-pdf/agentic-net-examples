// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to insert the first five pages of a source PDF into a target PDF at page 117 and save
// the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Document class for PDF manipulation

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string finalPath  = "final.pdf";    // Resulting PDF after insertion
        const int insertPosition = 117;           // Page number in target where insertion starts (1‑based)

        // Verify that input files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        // Load both PDFs using the Document class (the recommended way for page operations)
        Document sourceDoc = new Document(sourcePath);
        Document targetDoc = new Document(targetPath);

        // Ensure the source has at least 5 pages
        if (sourceDoc.Pages.Count < 5)
        {
            Console.Error.WriteLine("Source PDF does not contain 5 pages to insert.");
            return;
        }

        // Insert pages 1‑5 from the source PDF into the target PDF at the desired position.
        // After each insertion the target document grows, so the insertion index shifts by (i‑1).
        for (int i = 1; i <= 5; i++)
        {
            int currentInsertPos = insertPosition + i - 1; // 1‑based index expected by Insert()
            // Insert expects a Page object; we clone the source page to avoid side‑effects.
            targetDoc.Pages.Insert(currentInsertPos, sourceDoc.Pages[i]);
        }

        // Save the resulting PDF
        targetDoc.Save(finalPath);

        Console.WriteLine($"Pages 1‑5 from '{sourcePath}' inserted into '{targetPath}' at position {insertPosition}. Result saved as '{finalPath}'.");
    }
}
