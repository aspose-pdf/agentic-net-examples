using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "updated.pdf";

        // Verify that both source and target files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Pages 3 through 8 (inclusive) from the source PDF
        int[] pagesToInsert = new int[] { 3, 4, 5, 6, 7, 8 };

        // Insert the selected pages at position 73 in the target PDF and save as a new file
        var editor = new PdfFileEditor();
        bool ok = editor.Insert(targetPath, 73, sourcePath, pagesToInsert, outputPath);
        if (!ok)
        {
            Console.Error.WriteLine("Failed to insert pages.");
            return;
        }

        Console.WriteLine($"Pages 3‑8 from '{sourcePath}' inserted at page 73 of '{targetPath}'.");
        Console.WriteLine($"Result saved as '{outputPath}'.");
    }
}
