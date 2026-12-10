// Split PDF into Multiple Bulks by Page Ranges
//
// Shows how to split a PDF into separate bulk PDFs using defined page ranges with
// PdfFileEditor.SplitToBulks and save each MemoryStream as an individual PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputFolder = "SplitBulks";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Define the page ranges: 1‑3, 5‑7, 9‑10 as an int[][]
        int[][] pageRanges = new int[][]
        {
            new int[] { 1, 3 },
            new int[] { 5, 7 },
            new int[] { 9, 10 }
        };

        // Split the source PDF into the defined bulks. The method returns an array of MemoryStream.
        PdfFileEditor editor = new PdfFileEditor();
        MemoryStream[] bulks = editor.SplitToBulks(inputPath, pageRanges);

        // Save each MemoryStream as a uniquely named PDF file
        for (int i = 0; i < bulks.Length; i++)
        {
            // Reset stream position before reading
            bulks[i].Position = 0;

            string outPath = Path.Combine(outputFolder, $"output_part_{i + 1}.pdf");
            using (FileStream file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                bulks[i].CopyTo(file);
            }

            // Dispose the stream after saving
            bulks[i].Dispose();

            Console.WriteLine($"Saved bulk {i + 1} to '{outPath}'.");
        }
    }
}
