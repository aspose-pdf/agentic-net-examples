// Merge PDFs from Streams using PdfFileEditor
//
// Demonstrates loading two PDF files as read‑only streams, concatenating them with
// PdfFileEditor.Concatenate, and saving the merged result to a new file.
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

        if (!File.Exists(inputPath1) || !File.Exists(inputPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Open the source PDFs as read‑only streams and prepare an output stream.
        using (FileStream source1 = new FileStream(inputPath1, FileMode.Open, FileAccess.Read))
        using (FileStream source2 = new FileStream(inputPath2, FileMode.Open, FileAccess.Read))
        using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // PdfFileEditor does not implement IDisposable, so it is instantiated normally.
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two input streams into the output stream.
            editor.Concatenate(new Stream[] { source1, source2 }, output);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}