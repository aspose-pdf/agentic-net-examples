// Insert Pages from One PDF into Another Using PdfFileEditor
//
// Demonstrates how to insert pages 5‑9 from a source PDF into a target PDF at a specific position
// and save the result as a new file using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath = "combined.pdf"; // Resulting PDF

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

        try
        {
            // Copy the original target PDF to the output file so the original remains unchanged
            File.Copy(targetPath, outputPath, true);

            // Create the PdfFileEditor (does NOT implement IDisposable, so no using block)
            PdfFileEditor editor = new PdfFileEditor();

            // Define the pages to insert from the source PDF (pages 5 through 9 inclusive)
            int[] pagesToInsert = new int[] { 5, 6, 7, 8, 9 };

            // Insert the specified pages into the copied target PDF at page 16.
            // Signature: Insert(string targetFile, int insertLocation, string sourceFile, int[] sourcePages, string outputFile)
            bool inserted = editor.Insert(outputPath, 16, sourcePath, pagesToInsert, outputPath);

            if (inserted)
            {
                Console.WriteLine($"Pages 5‑9 from '{sourcePath}' inserted into '{targetPath}' at page 16.");
                Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Failed to insert pages. The operation returned false.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF insertion: {ex.Message}");
        }
    }
}
