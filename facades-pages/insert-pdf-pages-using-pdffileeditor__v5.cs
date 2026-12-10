// Insert Pages from One PDF into Another
//
// Demonstrates extracting pages 3‑7 from a source PDF and inserting them at page 43 of a target PDF
// using Aspose.Pdf.Facades.PdfFileEditor, then saving the result as a new file.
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

        // Verify that the input files exist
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

        // Pages to extract from the source PDF (inclusive)
        int startPage = 3;
        int endPage   = 7;

        // Page number in the target PDF where the extracted pages will be inserted (1‑based)
        int insertAtPage = 43;

        try
        {
            // PdfFileEditor.Insert overload expects:
            //   (targetFile, insertLocation, sourceFile, startPage, endPage, outputFile)
            var editor = new PdfFileEditor();
            bool ok = editor.Insert(targetPath, insertAtPage, sourcePath, startPage, endPage, outputPath);

            if (ok)
            {
                Console.WriteLine($"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' at page {insertAtPage}.");
                Console.WriteLine($"Updated PDF saved as '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Insertion failed (Insert returned false).");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
