// Split PDF into Multiple Segments Using PdfFileEditor
//
// Demonstrates how to split a source PDF into several separate files by specifying page ranges and
// using the PdfFileEditor.SplitToBulks method.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF that will be split
        const string inputPdf = "source.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Define the three output file names
        string[] outputFiles = new string[]
        {
            "segment_1.pdf",
            "segment_2.pdf",
            "segment_3.pdf"
        };

        // Create the page ranges: {11-13}, {15-17}, {19-20}
        int[][] pageRanges = new int[][]
        {
            new int[] { 11, 12, 13 },
            new int[] { 15, 16, 17 },
            new int[] { 19, 20 }
        };

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Split the source PDF into the defined bulks – this overload returns MemoryStream[]
            MemoryStream[] bulks = editor.SplitToBulks(inputPdf, pageRanges);

            // Save each bulk to the corresponding output file
            for (int i = 0; i < bulks.Length && i < outputFiles.Length; i++)
            {
                using (MemoryStream ms = bulks[i])
                {
                    ms.Position = 0; // ensure we read from the beginning
                    using (FileStream fs = new FileStream(outputFiles[i], FileMode.Create, FileAccess.Write))
                    {
                        ms.CopyTo(fs);
                    }
                }
            }

            Console.WriteLine("PDF split completed. Generated files:");
            foreach (string file in outputFiles)
                Console.WriteLine($" - {file}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split: {ex.Message}");
        }
    }
}
