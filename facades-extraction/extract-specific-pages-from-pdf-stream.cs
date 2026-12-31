// Extract Specific Pages from PDF to Stream
//
// Shows how to extract pages 3, 8, and 12 from a PDF using Aspose.Pdf.Facades.PdfFileEditor and
// write the result to a new PDF stream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";          // source PDF file
        const string outputPath = "stream_specific.pdf"; // destination PDF file

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Pages to extract – Aspose.Pdf uses 1‑based page numbers
        int[] pagesToExtract = new int[] { 3, 8, 12 };

        // Open the source PDF as a read‑only stream and the target as a write stream
        using (FileStream inputStream  = File.OpenRead(inputPath))
        using (FileStream outputStream = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
            PdfFileEditor editor = new PdfFileEditor();

            // Extract the specified pages from the input stream into the output stream
            editor.Extract(inputStream, pagesToExtract, outputStream);
        }

        Console.WriteLine($"Pages 3, 8, and 12 have been extracted to '{outputPath}'.");
    }
}