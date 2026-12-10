// Insert Pages from Source PDF into Target PDF
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileEditor to insert pages 4‑8 from a source PDF into a
// target PDF at a specific position and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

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

        // Ensure the result file does not already exist (optional – Insert will overwrite it)
        if (File.Exists(resultPath))
            File.Delete(resultPath);

        // Pages 4‑8 from source.pdf as an int[]
        int[] pagesToInsert = Enumerable.Range(4, 5).ToArray(); // 4,5,6,7,8

        // Insert the selected pages into the target PDF at page 110 and save as result.pdf.
        // Correct overload: Insert(string inputFile, int insertLocation, string portFile, int[] pageNumbers, string outputFile)
        var editor = new PdfFileEditor();
        bool success = editor.Insert(targetPath, 110, sourcePath, pagesToInsert, resultPath);

        if (success)
            Console.WriteLine($"Inserted pages 4‑8 from '{sourcePath}' into '{targetPath}' at page 110. Result saved as '{resultPath}'.");
        else
            Console.Error.WriteLine("Insert operation failed.");
    }
}
