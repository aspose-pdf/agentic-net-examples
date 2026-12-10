using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "merged.pdf";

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

        // Use PdfFileEditor.Insert with the correct 6‑argument overload:
        // Insert(inputFile, insertLocation, sourceFile, startPage, endPage, outputFile)
        var editor = new PdfFileEditor();
        bool ok = editor.Insert(targetPath, 74, sourcePath, 6, 9, outputPath);

        if (ok)
            Console.WriteLine($"Inserted pages 6‑9 from '{sourcePath}' into '{targetPath}' at page 74. Output saved as '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to insert pages.");
    }
}
