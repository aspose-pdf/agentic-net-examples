// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to insert pages 3‑6 from a source PDF into a target PDF at page 48 using
// Aspose.Pdf.Facades.PdfFileEditor and save the result as a new file.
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

        // Copy the target PDF to the output file so the original remains unchanged
        File.Copy(targetPath, outputPath, true);

        // Define the pages (3‑6) to be inserted from the source PDF
        int[] pagesToInsert = new int[] { 3, 4, 5, 6 };

        // Insert the selected pages into the output PDF at page 48
        // Correct overload: Insert(target, insertLocation, source, pageNumbers, output)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Insert(targetPath, 48, sourcePath, pagesToInsert, outputPath);

        Console.WriteLine($"Inserted pages {string.Join(",", pagesToInsert)} from '{sourcePath}' into '{targetPath}' at position 48. Saved as '{outputPath}'.");
    }
}
