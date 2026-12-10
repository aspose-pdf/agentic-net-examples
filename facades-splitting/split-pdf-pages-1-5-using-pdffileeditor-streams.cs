// Split PDF Pages 1-5 Using PdfFileEditor and Streams
//
// Demonstrates how to split the first five pages of a PDF by using
// Aspose.Pdf.Facades.PdfFileEditor.SplitFromFirst with input and output streams.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_1_5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF as a read‑only stream and the destination as a writeable stream.
        using (FileStream sourceStream = File.OpenRead(inputPath))
        using (FileStream destStream   = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable, so we do not wrap it in a using block.
            PdfFileEditor editor = new PdfFileEditor();

            // Split from the first page up to page 5 (inclusive) and write the result to destStream.
            editor.SplitFromFirst(sourceStream, 5, destStream);
        }

        Console.WriteLine($"Split PDF (pages 1‑5) saved to '{outputPath}'.");
    }
}