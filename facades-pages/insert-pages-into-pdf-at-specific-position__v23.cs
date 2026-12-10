// Insert Pages from One PDF into Another at Specific Position
//
// Shows how to insert the first two pages of a source PDF into a target PDF at page 31 using
// Aspose.Pdf's Document and Pages.Insert methods.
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
        const string outputPath = "combined.pdf"; // Resulting PDF

        // Verify files exist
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

        try
        {
            // Copy the original target PDF so the original file stays untouched.
            File.Copy(targetPath, outputPath, true);

            // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPages).
            Document targetDoc = new Document(outputPath);
            Document sourceDoc = new Document(sourcePath);

            // Ensure the source PDF has at least two pages.
            if (sourceDoc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Source PDF does not contain pages 1‑2 to insert.");
                return;
            }

            // Insert page 1 from source at position 31 in the target.
            // Pages.Insert uses a 1‑based index and inserts *before* the given index.
            targetDoc.Pages.Insert(31, sourceDoc.Pages[1]);

            // After the first insertion the newly inserted page occupies index 31.
            // Insert the second page from source after it (i.e., at index 32).
            targetDoc.Pages.Insert(32, sourceDoc.Pages[2]);

            // Save the combined PDF.
            targetDoc.Save(outputPath);

            Console.WriteLine($"Pages 1‑2 from '{sourcePath}' inserted at position 31. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
