// Insert Page Range into PDF at Specific Position
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 5‑7 from a source PDF
// into a target PDF at page 71 and save the combined document.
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
        const string outputPath = "combined.pdf";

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

        try
        {
            // PdfFileEditor does not implement IDisposable, so no using block is required
            PdfFileEditor editor = new PdfFileEditor();

            // The overload available in the referenced Aspose.Pdf version is:
            //   Insert(string sourceFile, int startPage, string targetFile, int[] insertAtPages, string outputFile)
            // It inserts a single page (startPage) from sourceFile into each page number listed in insertAtPages
            // of targetFile and writes the result to outputFile.
            // To insert a range (pages 5‑7) we call the method three times, each time inserting one page.

            // Work on a temporary copy of the target so we can repeatedly overwrite the same file.
            string workingPath = Path.GetTempFileName();
            File.Copy(targetPath, workingPath, true);

            for (int page = 5; page <= 7; page++)
            {
                // Insert the current page from source.pdf at page 71 of the working file.
                // The result is written back to the same working file.
                editor.Insert(sourcePath, page, workingPath, new int[] { 71 }, workingPath);
            }

            // After all insertions, copy the temporary file to the requested output location.
            File.Copy(workingPath, outputPath, true);
            File.Delete(workingPath);

            Console.WriteLine($"Pages 5‑7 from '{sourcePath}' inserted at page 71 of '{targetPath}'. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
