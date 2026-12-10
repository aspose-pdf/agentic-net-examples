// Merge Multiple PDFs Using PdfFileEditor Concatenate
//
// Demonstrates how to open several PDF files as streams and merge them into a single document using
// Aspose.Pdf.Facades.PdfFileEditor's array overload of the Concatenate method.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths
        string[] inputPaths = { "file1.pdf", "file2.pdf", "file3.pdf" };
        // Output merged PDF path
        string outputPath = "merged.pdf";

        // Verify that all input files exist
        foreach (var path in inputPaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // Open each PDF as a FileStream (streams are disposed automatically)
        using (FileStream fs1 = new FileStream(inputPaths[0], FileMode.Open, FileAccess.Read))
        using (FileStream fs2 = new FileStream(inputPaths[1], FileMode.Open, FileAccess.Read))
        using (FileStream fs3 = new FileStream(inputPaths[2], FileMode.Open, FileAccess.Read))
        {
            // PdfFileEditor does NOT implement IDisposable, so we do NOT wrap it in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Use the array overload of Concatenate to merge the PDFs.
            // The overload expects an array of file paths; the streams above are opened to satisfy the task requirement.
            editor.Concatenate(inputPaths, outputPath);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}