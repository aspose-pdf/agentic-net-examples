// Split PDF into Multiple Bulks and Save as Separate Files
//
// Shows how to define page ranges, split a PDF into those bulks using PdfFileEditor.SplitToBulks,
// and write each resulting MemoryStream to its own PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Define bulk page ranges: 1‑2, 4‑5, 7‑9 using the int[][] overload required by SplitToBulks
        int[][] pageRanges = new int[][]
        {
            new int[] { 1, 2 },
            new int[] { 4, 5 },
            new int[] { 7, 9 }
        };

        // Split the source PDF into the defined bulks – the method returns an array of MemoryStream objects
        PdfFileEditor editor = new PdfFileEditor();
        MemoryStream[] bulks = editor.SplitToBulks(inputPdf, pageRanges);

        // Save each MemoryStream as an individual PDF file
        for (int i = 0; i < bulks.Length; i++)
        {
            // Ensure the stream is positioned at the beginning
            bulks[i].Position = 0;

            string outPath = $"bulk_{i + 1}.pdf";

            // Write the stream contents to a file
            using (FileStream file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                bulks[i].CopyTo(file);
            }

            Console.WriteLine($"Saved bulk {i + 1} to {outPath}");

            // Dispose the stream after it has been saved
            bulks[i].Dispose();
        }
    }
}
