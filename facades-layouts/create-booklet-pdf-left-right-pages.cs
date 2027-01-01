// Create Booklet PDF Using Streams with Left/Right Page Order
//
// Demonstrates how to generate a booklet PDF by providing custom left‑hand and right‑hand page
// sequences using PdfFileEditor with input and output streams.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "booklet_stream_lr.pdf";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define the left‑hand and right‑hand page order for the booklet.
        // Adjust these arrays to match the desired pagination.
        int[] leftPages  = new int[] { 4, 2, 6, 8 };
        int[] rightPages = new int[] { 1, 3, 5, 7 };

        // Create FileStreams for the source and destination PDFs.
        // Streams are wrapped in using blocks for deterministic disposal.
        using (FileStream inputStream  = File.OpenRead(inputPath))
        using (FileStream outputStream = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable, so it is NOT wrapped in a using block.
            PdfFileEditor editor = new PdfFileEditor();

            // Create a booklet using the specified left/right page arrays.
            // This overload works with input and output streams.
            editor.MakeBooklet(inputStream, outputStream, leftPages, rightPages);
        }

        Console.WriteLine($"Booklet created successfully: {outputPath}");
    }
}