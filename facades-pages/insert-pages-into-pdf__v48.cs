// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to copy pages 3‑5 from a source PDF and insert them at page 32 of a target PDF
// using Aspose.Pdf's PdfFileEditor. The result is saved as a new PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfFileEditor lives in this namespace

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "final.pdf";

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

        // Pages to copy from the source PDF (1‑based indices)
        int[] pagesToInsert = new int[] { 3, 4, 5 };
        // Position in the target PDF where the first inserted page will appear (1‑based)
        const int insertAtPage = 32;

        // Use PdfFileEditor.Insert – this method handles copying pages internally.
        PdfFileEditor editor = new PdfFileEditor();
        try
        {
            editor.Insert(targetPath, insertAtPage, sourcePath, pagesToInsert, outputPath);
            Console.WriteLine($"Inserted pages {pagesToInsert[0]}-{pagesToInsert[pagesToInsert.Length - 1]} from '{sourcePath}' into '{targetPath}' at page {insertAtPage}. Saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
