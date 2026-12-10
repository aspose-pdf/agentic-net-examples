// Insert Pages from One PDF into Another
//
// Shows how to insert pages 4‑6 from a source PDF into a target PDF at page 12 and save the result
// using Aspose.Pdf.Facades.PdfFileEditor.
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

        // Insert pages 4‑6 from source.pdf into target.pdf at page 12 and save as final.pdf
        var editor = new PdfFileEditor();
        // Signature: Insert(string targetFile, int insertAtPage, string sourceFile, int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 12, sourcePath, 4, 6, outputPath);

        Console.WriteLine($"Inserted pages 4‑6 from '{sourcePath}' into '{targetPath}' at page 12, saved as '{outputPath}'.");
    }
}
