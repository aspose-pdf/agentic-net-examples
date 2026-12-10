// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to extract pages 3‑5 from a source PDF and insert them into a target PDF at page 51,
// then save the combined document using Aspose.Pdf.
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
        const string outputPath = "combined.pdf";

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

        // Load the PDFs
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Build a temporary document that contains only pages 3‑5 from the source PDF
        Document pagesToInsert = new Document();
        for (int i = 3; i <= 5; i++)
        {
            if (i <= sourceDoc.Pages.Count)
                pagesToInsert.Pages.Add(sourceDoc.Pages[i]);
        }

        // Insert the selected pages at page 51 (1‑based). If the target has fewer pages,
        // the Insert method will place the pages at the end.
        int insertAt = Math.Min(51, targetDoc.Pages.Count + 1);
        targetDoc.Pages.Insert(insertAt, pagesToInsert.Pages);

        // Save the combined PDF
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 3‑5 from '{sourcePath}' inserted into '{targetPath}' at page 51.");
        Console.WriteLine($"Result saved to '{outputPath}'.");
    }
}
