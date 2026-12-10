// Split PDF into Three Page Ranges
//
// Demonstrates how to split a PDF into multiple page ranges using
// Aspose.Pdf.Facades.PdfFileEditor.SplitToBulks and save each range as a separate file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Path to the source PDF
        const string inputPath = "input.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Define output file names for each range
        string[] outputFiles = { "range1.pdf", "range2.pdf", "range3.pdf" };

        // Define page ranges: each inner array contains start and end page (inclusive)
        // Example: pages 1‑3, 4‑6, 7‑9
        int[][] pageRanges = new int[3][];
        pageRanges[0] = new int[] { 1, 3 };
        pageRanges[1] = new int[] { 4, 6 };
        pageRanges[2] = new int[] { 7, 9 };

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Split the source PDF into the defined bulks. The method returns an array of MemoryStream objects.
            MemoryStream[] bulks = editor.SplitToBulks(inputPath, pageRanges);

            // Save each bulk to its corresponding output file.
            for (int i = 0; i < bulks.Length && i < outputFiles.Length; i++)
            {
                using (FileStream fs = new FileStream(outputFiles[i], FileMode.Create, FileAccess.Write))
                {
                    bulks[i].WriteTo(fs);
                }
                bulks[i].Dispose();
            }

            Console.WriteLine("PDF successfully split into three ranges:");
            for (int i = 0; i < outputFiles.Length; i++)
            {
                Console.WriteLine($"  {outputFiles[i]} (pages {pageRanges[i][0]}‑{pageRanges[i][1]})");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split operation: {ex.Message}");
        }
    }
}
