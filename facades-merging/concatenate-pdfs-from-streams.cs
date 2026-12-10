// Concatenate PDFs from Streams using PdfFileEditor
//
// Demonstrates how to merge two PDF files by reading them as streams, concatenating them with
// Aspose.Pdf.Facades.PdfFileEditor, and outputting the result to a MemoryStream (and optionally a
// file).
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the source PDF files
        const string inputPath1 = "first.pdf";
        const string inputPath2 = "second.pdf";

        // Verify that both source files exist
        if (!File.Exists(inputPath1) || !File.Exists(inputPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Open the source files as read‑only streams and create an output memory stream
        using (FileStream stream1 = File.OpenRead(inputPath1))
        using (FileStream stream2 = File.OpenRead(inputPath2))
        using (MemoryStream outputStream = new MemoryStream())
        {
            // PdfFileEditor does not implement IDisposable, so instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two input streams into the output memory stream
            Stream[] sources = new Stream[] { stream1, stream2 };
            editor.Concatenate(sources, outputStream);

            // Reset the output stream position if you need to read from it
            outputStream.Position = 0;

            // Optionally write the concatenated PDF to a file for verification
            const string resultPath = "merged.pdf";
            File.WriteAllBytes(resultPath, outputStream.ToArray());
            Console.WriteLine($"Merged PDF saved to '{resultPath}'.");
        }
        // All streams are disposed automatically by the using blocks
    }
}