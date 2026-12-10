// Split First 12 Pages from PDF Using PdfFileEditor
//
// Demonstrates opening a PDF as a stream, extracting the first twelve pages with
// PdfFileEditor.SplitFromFirst, and saving the result to a new PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "first12pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF as a read‑only stream
        using (FileStream inputStream = File.OpenRead(inputPath))
        // Create the destination PDF as a writeable stream
        using (FileStream outputStream = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable, so it is not wrapped in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Split the first 12 pages from the source stream and write them to the output stream
            editor.SplitFromFirst(inputStream, 12, outputStream);
        }

        Console.WriteLine($"First 12 pages saved to '{outputPath}'.");
    }
}