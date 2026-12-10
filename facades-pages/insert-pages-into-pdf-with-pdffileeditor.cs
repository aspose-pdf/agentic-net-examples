// Insert Pages into PDF with PdfFileEditor
//
// Shows how to insert pages 6‑9 from a source PDF into a target PDF at page 33 using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "updated.pdf";

        // Verify that the source and target PDFs exist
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

        // Pages to insert (1‑based indices)
        int[] pagesToInsert = { 6, 7, 8, 9 };

        // Insert after page 32 so the new pages become page 33‑36 in the result.
        // If you need to insert *before* page 33, use 32 as the insert position.
        int insertAfterPage = 32;

        // Use PdfFileEditor to perform the insertion.
        var editor = new PdfFileEditor();
        // Correct argument order: source PDF, insert position, target PDF, pages to copy, output PDF
        editor.Insert(sourcePath, insertAfterPage, targetPath, pagesToInsert, outputPath);

        Console.WriteLine($"Inserted pages 6‑9 from '{sourcePath}' into '{targetPath}' at page 33. Saved as '{outputPath}'.");
    }
}
