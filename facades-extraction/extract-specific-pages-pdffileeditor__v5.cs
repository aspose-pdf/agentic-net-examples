// Extract Specific Pages from PDF Using PdfFileEditor
//
// Demonstrates how to extract pages 4, 8, 12, and 16 from a PDF by deleting all other pages using
// Aspose.Pdf.Facades.PdfFileEditor with input and output streams.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Path to the source PDF file (could be any stream source)
        const string sourcePath = "input.pdf";
        // Path for the resulting PDF containing only pages 4,8,12,16
        const string outputPath = "stream_quarter.pdf";

        // Define the pages to extract (1‑based indexing)
        int[] pagesToExtract = new int[] { 4, 8, 12, 16 };

        // Ensure the source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Use streams for both input and output as required
        using (FileStream inputStream = File.OpenRead(sourcePath))
        using (FileStream outputStream = File.Create(outputPath))
        {
            // PdfFileEditor provides the Delete overload that works with streams
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Delete all pages except the ones we want – the Delete method keeps the specified pages
            // Signature: Delete(Stream input, int[] pages, Stream output)
            editor.Delete(inputStream, pagesToExtract, outputStream);
        }

        Console.WriteLine($"Extracted pages saved to '{outputPath}'.");
    }
}