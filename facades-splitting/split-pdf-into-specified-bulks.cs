// Split PDF into Specified Bulks and Save as Separate Files
//
// Demonstrates how to define page ranges, split a PDF into multiple bulks using
// Aspose.Pdf.Facades.PdfFileEditor, and write each resulting MemoryStream to its own PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Define bulk page ranges: pages 2‑4 and 6‑9 (1‑based indexing)
        // The SplitToBulks overload expects an int[][] where each inner array
        // contains the start and end page numbers.
        int[][] bulkRanges = new int[][]
        {
            new int[] { 2, 4 },
            new int[] { 6, 9 }
        };

        // Split the PDF into bulks; the method returns an array of MemoryStreams.
        PdfFileEditor editor = new PdfFileEditor();
        MemoryStream[] bulkStreams = editor.SplitToBulks(inputPdfPath, bulkRanges);

        // Write each MemoryStream to a separate PDF file.
        for (int i = 0; i < bulkStreams.Length; i++)
        {
            // Ensure the stream is positioned at the beginning.
            bulkStreams[i].Position = 0;

            string outputPath = $"bulk_{i + 1}.pdf";
            using (FileStream outputFile = File.Create(outputPath))
            {
                bulkStreams[i].CopyTo(outputFile);
            }

            // Dispose the MemoryStream after it has been written.
            bulkStreams[i].Dispose();

            Console.WriteLine($"Created: {outputPath}");
        }
    }
}
