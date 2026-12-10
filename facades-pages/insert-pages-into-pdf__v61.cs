// Insert Pages from One PDF into Another
//
// Shows how to insert specific pages (4‑5) from a source PDF into a target PDF at page 19 using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath = "merged.pdf";   // Resulting PDF

        // Verify input files exist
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

        // Use PdfFileEditor to insert pages from source into target.
        // Insert inserts *before* the specified page index (1‑based).
        // To place the pages at position 19, we pass 19 as the insert index.
        var editor = new PdfFileEditor();
        editor.Insert(targetPath, 19, sourcePath, new int[] { 4, 5 }, outputPath);

        Console.WriteLine($"Pages 4‑5 from '{sourcePath}' inserted into '{outputPath}' at page 19.");
    }
}
