// Extract PDF Pages to Stream Using PdfFileEditor
//
// Demonstrates how to extract pages 7 through 14 from a PDF using Aspose.Pdf.Facades.PdfFileEditor
// and save the result to a new PDF stream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stream_7_14.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF as a stream and create the destination stream
        using (FileStream sourceStream = File.OpenRead(inputPath))
        using (FileStream destStream = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable, so we just instantiate it
            PdfFileEditor editor = new PdfFileEditor();

            // Extract pages 7 through 14 (inclusive) from the source stream into the destination stream
            editor.Extract(sourceStream, 7, 14, destStream);
        }

        Console.WriteLine($"Pages 7‑14 extracted to '{outputPath}'.");
    }
}