// Extract Page Range from PDF Stream
//
// Demonstrates how to extract consecutive pages (6‑12) from a PDF using a stream with
// Aspose.Pdf.Facades.PdfFileEditor and save the result to a new PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the source PDF and the extracted range output
        const string sourcePath = "source.pdf";
        const string outputPath = "stream_range_extracted.pdf";

        // Verify source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Open the source PDF as a stream
        using (FileStream sourceStream = File.OpenRead(sourcePath))
        // Prepare an output stream that will hold the extracted pages
        using (MemoryStream outputStream = new MemoryStream())
        {
            // PdfFileEditor.Extract expects the signature:
            //   Extract(Stream inputPdf, int startPage, int endPage, Stream outputPdf)
            // Pages are 1‑based and the range is inclusive.
            PdfFileEditor editor = new PdfFileEditor();
            editor.Extract(sourceStream, 6, 12, outputStream);

            // Write the extracted pages to the destination file
            File.WriteAllBytes(outputPath, outputStream.ToArray());
        }

        Console.WriteLine($"Pages 6‑12 extracted to '{outputPath}'.");
    }
}
