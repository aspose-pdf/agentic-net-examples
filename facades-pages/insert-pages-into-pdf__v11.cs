// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 4‑9 from a source PDF into a
// target PDF at page 49 and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input files
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string sourcePath = "source.pdf";   // PDF providing pages 4‑9
        const string outputPath = "merged.pdf";   // Resulting PDF

        // Insertion parameters
        int insertAtPage = 49;   // Insert after this page in the target document (1‑based)
        int startPage   = 4;    // First page to take from source.pdf (inclusive)
        int endPage     = 9;    // Last page to take from source.pdf (inclusive)

        // Verify that the files exist before proceeding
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

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Insert the specified page range from source.pdf into target.pdf at the desired location
        // Signature: Insert(string inputFile, int insertLocation, string sourceFile,
        //                  int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, insertAtPage, sourcePath, startPage, endPage, outputPath);

        Console.WriteLine($"Inserted pages {startPage}-{endPage} from '{sourcePath}' into '{targetPath}' at page {insertAtPage}.");
        Console.WriteLine($"Merged document saved as '{outputPath}'.");
    }
}