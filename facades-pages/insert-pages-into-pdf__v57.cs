// Insert Pages from One PDF into Another
//
// Shows how to insert pages 4‑6 from a source PDF into a target PDF at page 55 using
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
        const string resultPath = "result.pdf";

        // Verify that the source and target files exist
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

        // PdfFileEditor does not require binding or a separate Save call.
        // Use the Insert overload that takes the target file, insert position,
        // source file, start page, end page and the output file.
        var editor = new PdfFileEditor();
        bool success = editor.Insert(targetPath, 55, sourcePath, 4, 6, resultPath);

        if (success)
        {
            Console.WriteLine($"Inserted pages 4‑6 from '{sourcePath}' into '{targetPath}' at page 55. Result saved as '{resultPath}'.");
        }
        else
        {
            Console.Error.WriteLine("Failed to insert pages. Check the input files and page numbers.");
        }
    }
}
