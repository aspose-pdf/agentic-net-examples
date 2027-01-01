// Concatenate PDFs from Streams
//
// Demonstrates loading two PDF files as read‑only streams, merging them with
// PdfFileEditor.Concatenate, and writing the combined document to a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath1 = "first.pdf";
        const string inputPath2 = "second.pdf";
        const string outputPath = "merged.pdf";

        // Verify that the source files exist
        if (!File.Exists(inputPath1))
        {
            Console.Error.WriteLine($"File not found: {inputPath1}");
            return;
        }
        if (!File.Exists(inputPath2))
        {
            Console.Error.WriteLine($"File not found: {inputPath2}");
            return;
        }

        // Open the source PDFs as read‑only streams and the destination as a writeable stream
        using (FileStream stream1 = File.OpenRead(inputPath1))
        using (FileStream stream2 = File.OpenRead(inputPath2))
        using (FileStream outStream = File.Create(outputPath))
        {
            // PdfFileEditor does not implement IDisposable, so it is instantiated without a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two input streams into the output stream
            editor.Concatenate(new Stream[] { stream1, stream2 }, outStream);
        }

        Console.WriteLine($"PDF files concatenated to '{outputPath}'.");
    }
}