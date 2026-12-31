// Extract Specific Pages from PDF using PdfFileEditor
//
// Demonstrates how to extract pages 13, 26, and 39 from a PDF by loading it into a memory stream
// and using Aspose.Pdf.Facades.PdfFileEditor to write the selected pages to a new file.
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
        const string outputPath = "odd_multiple.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF into a memory stream.
        using var sourceStream = new MemoryStream(File.ReadAllBytes(inputPath));
        // Destination stream will receive the extracted pages.
        using var destStream = new MemoryStream();

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly.
        PdfFileEditor editor = new PdfFileEditor();

        // Pages are 1‑based in Aspose.Pdf.
        int[] pagesToExtract = new[] { 13, 26, 39 };

        // Use the overload that works with streams: Extract(Stream source, int[] pages, Stream destination).
        editor.Extract(sourceStream, pagesToExtract, destStream);

        // Write the extracted pages to the output file.
        File.WriteAllBytes(outputPath, destStream.ToArray());

        Console.WriteLine($"Pages 13, 26, 39 have been extracted to '{outputPath}'.");
    }
}
