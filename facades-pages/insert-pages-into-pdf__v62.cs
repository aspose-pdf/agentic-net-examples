// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 3‑9 from a source PDF
// into a target PDF at a specific position and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // pages to be inserted
        const string targetPath = "target.pdf";   // original document
        const string finalPath  = "final.pdf";    // result after insertion

        // Ensure the source and target files exist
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

        try
        {
            // Work on a copy of the target document.
            File.Copy(targetPath, finalPath, true);

            // PdfFileEditor does not implement IDisposable, so we use a plain instance.
            var editor = new PdfFileEditor();

            // Insert pages 3‑9 from source.pdf into final.pdf at page 22.
            // Signature: Insert(string inputFile, int insertLocation,
            //                  string portFile, int startPage, int endPage, string outputFile)
            bool success = editor.Insert(finalPath, 22, sourcePath, 3, 9, finalPath);

            if (success)
                Console.WriteLine($"Pages 3‑9 from '{sourcePath}' inserted into '{finalPath}' at page 22.");
            else
                Console.Error.WriteLine("Insert operation failed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
