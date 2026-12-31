// Extract Page Range from PDF to Stream
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract pages 15‑25 from a PDF file
// using FileStream objects and save the result to a new PDF file.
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
        const string outputPath = "stream_range.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF and the destination PDF as streams.
        // Using statements ensure the streams are disposed correctly.
        using (FileStream sourceStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream destStream   = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it normally.
            PdfFileEditor editor = new PdfFileEditor();

            // Extract pages 15 through 25 (inclusive) from the source stream into the destination stream.
            editor.Extract(sourceStream, 15, 25, destStream);
        }

        Console.WriteLine($"Pages 15‑25 have been extracted to '{outputPath}'.");
    }
}