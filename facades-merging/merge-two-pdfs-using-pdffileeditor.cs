// Merge Two PDFs Using FileStreams
//
// Shows how to open two PDF files as FileStream objects, concatenate them with
// PdfFileEditor.Concatenate, and write the merged PDF to disk.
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

        if (!File.Exists(inputPath1) || !File.Exists(inputPath2))
        {
            Console.Error.WriteLine("One or both input files not found.");
            return;
        }

        // Open the source PDFs as FileStreams and the destination as a write stream
        using (FileStream source1 = new FileStream(inputPath1, FileMode.Open, FileAccess.Read))
        using (FileStream source2 = new FileStream(inputPath2, FileMode.Open, FileAccess.Read))
        using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // PdfFileEditor does NOT implement IDisposable, so it is not wrapped in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two PDF streams into the output stream
            editor.Concatenate(new Stream[] { source1, source2 }, output);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}