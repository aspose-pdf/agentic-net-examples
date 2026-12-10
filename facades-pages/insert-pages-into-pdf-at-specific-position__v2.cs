// Insert Pages from One PDF into Another at Specific Position
//
// Demonstrates how to insert pages 1‑5 from a source PDF into a target PDF at page 36 using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // Included as per requirement

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "combined.pdf";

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
            // Load both PDFs inside using blocks for deterministic disposal
            using (Document targetDoc = new Document(targetPath))
            using (Document sourceDoc = new Document(sourcePath))
            {
                // Desired insertion position (1‑based). If the target has fewer pages,
                // insert at the end of the document.
                int insertPos = 36;
                if (insertPos > targetDoc.Pages.Count + 1)
                {
                    insertPos = targetDoc.Pages.Count + 1;
                }

                // Insert pages 1‑5 from the source PDF into the target PDF
                for (int i = 1; i <= 5 && i <= sourceDoc.Pages.Count; i++)
                {
                    // Insert a copy of the source page at the current position
                    targetDoc.Pages.Insert(insertPos, sourceDoc.Pages[i]);
                    // Advance the insertion index so subsequent pages keep order
                    insertPos++;
                }

                // Save the combined document
                targetDoc.Save(outputPath);
            }

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}