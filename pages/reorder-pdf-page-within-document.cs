// Reorder PDF Page Within Document
//
// Shows how to move a specific page (page 7) to a new position (index 2) in a PDF using Aspose.Pdf
// and save the result.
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
                // Ensure the document has at least 7 pages
                if (doc.Pages.Count < 7)
                {
                    Console.Error.WriteLine("Document does not contain 7 pages.");
                    return;
                }

                // Aspose.Pdf uses 1‑based page indexing.
                // Move page 7 to position 2 by inserting and then deleting the original.
                int sourceIndex = 7; // page to move (1‑based)
                int targetIndex = 2; // new position (1‑based)

                // Keep a reference to the page we want to move
                Page pageToMove = doc.Pages[sourceIndex];

                // Insert the page at the target position
                doc.Pages.Insert(targetIndex, pageToMove);

                // Determine the index of the original page after insertion and delete it
                int deleteIndex = sourceIndex >= targetIndex ? sourceIndex + 1 : sourceIndex;
                doc.Pages.Delete(deleteIndex);

                // Save the modified document as PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Page reordered and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
