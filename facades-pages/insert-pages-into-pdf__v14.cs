// Insert Pages from One PDF into Another
//
// Shows how to insert pages 2‑4 from a source PDF into a target PDF at page 53 using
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

        // Verify that source and target files exist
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

        // Pages 2‑4 from the source PDF (inclusive)
        int[] pagesToInsert = new int[] { 2, 3, 4 };

        // Insert before page 53 in the target PDF
        int insertAtPage = 53;

        // Use PdfFileEditor.Insert – the target PDF comes first, then the insert location,
        // then the source PDF and the page numbers to copy, finally the output file.
        var editor = new PdfFileEditor();
        bool success = editor.Insert(targetPath, insertAtPage, sourcePath, pagesToInsert, outputPath);

        if (success)
        {
            Console.WriteLine($"Pages {string.Join(",", pagesToInsert)} from '{sourcePath}' inserted into '{outputPath}' at page {insertAtPage}.");
        }
        else
        {
            Console.Error.WriteLine("Insert operation failed.");
        }
    }
}
