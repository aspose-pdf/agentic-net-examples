// Insert Pages from One PDF into Another
//
// Shows how to insert pages 1‑2 from a source PDF into a target PDF at page 50 using Aspose.Pdf's
// Document and page collection APIs.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

        // Verify that the input files exist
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
            // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPage in recent versions)
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Insert pages 1‑2 from source.pdf into target.pdf at page 50.
            // Insert inserts *before* the specified page number, so we insert at 50.
            // Insert pages in reverse order to preserve the original sequence.
            for (int i = sourceDoc.Pages.Count; i >= 1; i--)
            {
                // Only insert the required range (pages 1‑2). Adjust if the source has fewer pages.
                if (i > 2) continue; // skip pages beyond the requested range
                targetDoc.Pages.Insert(50, sourceDoc.Pages[i]);
            }

            // Save the resulting PDF
            targetDoc.Save(resultPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
