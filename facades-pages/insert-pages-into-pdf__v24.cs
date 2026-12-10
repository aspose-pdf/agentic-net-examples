// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 2‑7 from a source PDF into a
// target PDF at page 87 and save the result as a new file.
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
        const string outputPath = "final.pdf";

        // Verify that both source and target PDFs exist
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

        // Pages 2 through 7 (inclusive) from the source PDF
        int[] pagesToInsert = new int[] { 2, 3, 4, 5, 6, 7 };

        // Insert after page 87 of the target PDF
        int insertAtPage = 87;

        // PdfFileEditor does NOT implement IDisposable, so no using block
        PdfFileEditor editor = new PdfFileEditor();

        // Correct argument order for Insert:
        // Insert(string sourcePdfPath, int insertAtPage, string targetPdfPath, int[] sourcePages, string outputPdfPath)
        editor.Insert(sourcePath, insertAtPage, targetPath, pagesToInsert, outputPath);

        Console.WriteLine($"Pages 2‑7 from '{sourcePath}' inserted into '{targetPath}' at page {insertAtPage}. Output saved to '{outputPath}'.");
    }
}
