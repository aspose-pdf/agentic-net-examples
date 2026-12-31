// Extract Specific Pages from PDF Using Streams
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract selected pages (5, 10, 15,
// 20) from a PDF by reading from a FileStream and writing the result to another FileStream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "stream_array.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Pages to extract (1‑based indexing)
        int[] pagesToExtract = new int[] { 5, 10, 15, 20 };

        // Open the source and destination streams inside using blocks for deterministic disposal
        using (FileStream inputStream  = new FileStream(inputPath,  FileMode.Open,  FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PdfFileEditor editor = new PdfFileEditor();

            // Extract the specified pages from the input stream and write them to the output stream
            editor.Extract(inputStream, pagesToExtract, outputStream);
        }

        Console.WriteLine($"Pages extracted successfully to '{outputPath}'.");
    }
}