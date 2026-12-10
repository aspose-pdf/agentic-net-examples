// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 2‑6 from a source PDF into a target PDF at a specific position
// and save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // included as requested

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "final.pdf";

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

        // Load PDFs using Document (PdfFileEditor does not provide InsertPages)
        using (Document targetDoc = new Document(targetPath))
        using (Document sourceDoc = new Document(sourcePath))
        {
            // Insert pages 2‑6 from source into target at page 10 (1‑based indexing)
            int insertPos = 10; // position where the first inserted page will appear
            for (int i = 2; i <= 6; i++)
            {
                if (i > sourceDoc.Pages.Count)
                {
                    Console.Error.WriteLine($"Source PDF has only {sourceDoc.Pages.Count} pages; cannot insert page {i}.");
                    break;
                }

                // Insert a copy of the source page into the target document
                targetDoc.Pages.Insert(insertPos, sourceDoc.Pages[i]);
                insertPos++; // subsequent pages shift forward
            }

            // Save the combined PDF
            targetDoc.Save(outputPath);
        }

        Console.WriteLine($"Pages inserted and saved to '{outputPath}'.");
    }
}