// Concatenate Two PDFs Using Streams
//
// Shows how to merge two PDF files into a single document by opening them as file streams and
// calling Aspose.Pdf.Facades.PdfFileEditor.Concatenate, then writing the merged PDF to an output
// stream.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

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

        // Verify input files exist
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

        // Open input streams and output stream inside using blocks for deterministic disposal
        using (FileStream stream1 = File.OpenRead(inputPath1))
        using (FileStream stream2 = File.OpenRead(inputPath2))
        using (FileStream outStream = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block for it
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two PDF streams into the output stream
            editor.Concatenate(new Stream[] { stream1, stream2 }, outStream);
        }

        Console.WriteLine($"PDFs concatenated successfully to '{outputPath}'.");
    }
}