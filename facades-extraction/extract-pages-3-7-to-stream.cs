// Extract Pages 3‑7 from PDF Stream
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract a range of pages from a PDF
// provided as a read‑only stream and save the result to a writable stream.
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
        const string outputPath = "stream_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF as a read‑only stream and the destination as a writeable stream.
        using (FileStream sourceStream = File.OpenRead(inputPath))
        using (FileStream destStream   = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it normally.
            PdfFileEditor editor = new PdfFileEditor();

            // Extract pages 3 through 7 (inclusive) from the source stream into the destination stream.
            editor.Extract(sourceStream, 3, 7, destStream);
        }

        Console.WriteLine($"Pages 3‑7 have been extracted to '{outputPath}'.");
    }
}