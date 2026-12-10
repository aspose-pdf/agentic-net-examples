// Reorder Page 9 To Index 3 Within The Same Pdf And Save The Modified Document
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
        const string outputPath = "reordered.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify the document has at least 9 pages (1‑based indexing)
                if (doc.Pages.Count < 9)
                {
                    Console.Error.WriteLine("The document contains fewer than 9 pages.");
                    return;
                }

                // Move page 9 to position 3 (both indices are 1‑based)
                // Aspose.Pdf.PageCollection does not have a Move method, so we insert
                // the page at the target index and then delete its original occurrence.
                int sourceIndex = 9; // original page number (1‑based)
                int targetIndex = 3; // desired new position (1‑based)

                // Get the page to move
                Page pageToMove = doc.Pages[sourceIndex];

                // Insert the page before the target position
                doc.Pages.Insert(targetIndex, pageToMove);

                // Determine the index of the original page after insertion and delete it
                int deleteIndex = sourceIndex >= targetIndex ? sourceIndex + 1 : sourceIndex;
                doc.Pages.Delete(deleteIndex);

                // Save the modified document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Reordered PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
