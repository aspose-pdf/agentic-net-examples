// Concatenate Two PDFs Using Streams
//
// Shows how to merge two PDF files into a single document by opening them as read‑only streams and
// using Aspose.Pdf.Facades.PdfFileEditor.Concatenate to write the merged PDF to an output stream.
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

        // Open input PDFs as read‑only streams and output PDF as write‑only stream
        using (FileStream stream1 = new FileStream(inputPath1, FileMode.Open, FileAccess.Read))
        using (FileStream stream2 = new FileStream(inputPath2, FileMode.Open, FileAccess.Read))
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate normally
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two input streams into the output stream
            editor.Concatenate(new Stream[] { stream1, stream2 }, outStream);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}