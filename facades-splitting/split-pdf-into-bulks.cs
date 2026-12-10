// Split PDF into Specified Page Ranges and Save as Separate PDFs
//
// Shows how to define multiple page ranges, split a PDF into those bulks using
// PdfFileEditor.SplitToBulks, and write each resulting MemoryStream to an individual PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputFolder = "Bulks";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Define bulk page ranges: 3‑5 and 8‑10 as int[][]
        int[][] pageRanges = new int[][]
        {
            new int[] { 3, 5 },
            new int[] { 8, 10 }
        };

        // Split the PDF into bulks; each bulk is returned as a MemoryStream
        PdfFileEditor editor = new PdfFileEditor();
        MemoryStream[] bulks = editor.SplitToBulks(inputPath, pageRanges);

        // Save each bulk MemoryStream as a separate PDF file
        for (int i = 0; i < bulks.Length; i++)
        {
            using (MemoryStream ms = bulks[i])
            {
                ms.Position = 0; // ensure reading from start
                string outPath = Path.Combine(outputFolder, $"bulk_{i + 1}.pdf");
                using (FileStream file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    ms.CopyTo(file);
                }
                Console.WriteLine($"Saved bulk {i + 1} to '{outPath}'.");
            }
        }
    }
}
