// Insert Pages from One PDF into Another
//
// Shows how to insert pages 3‑6 from a source PDF into a target PDF at a specified page number
// using Aspose.Pdf's PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath   = "source.pdf";   // PDF containing pages 3‑6 to insert
        const string targetPath   = "target.pdf";   // PDF into which pages will be inserted
        const string updatedPath  = "updated.pdf";  // Resulting PDF after insertion
        const int   insertAtPage = 23;              // Page number in target where insertion occurs

        // Verify that input files exist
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
            // Define the page numbers from the source PDF to be inserted.
            int[] sourcePages = new int[] { 3, 4, 5, 6 };

            // Insert the selected pages into the target PDF at the specified position.
            // Signature: Insert(string targetPdfPath, int targetPageNumber,
            //                 string sourcePdfPath, int[] sourcePageNumbers, string outputPdfPath)
            var editor = new PdfFileEditor();
            bool ok = editor.Insert(targetPath, insertAtPage, sourcePath, sourcePages, updatedPath);

            if (ok)
            {
                Console.WriteLine($"Pages 3‑6 from '{sourcePath}' inserted into '{targetPath}' at page {insertAtPage}.");
                Console.WriteLine($"Updated PDF saved as '{updatedPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Insertion failed. See Aspose.PDF logs for details.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
