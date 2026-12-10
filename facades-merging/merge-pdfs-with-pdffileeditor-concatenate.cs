// Merge PDFs with PdfFileEditor Concatenate
//
// Demonstrates how to merge two PDF files by providing their streams to PdfFileEditor.Concatenate
// and writing the combined result to an output FileStream.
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
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";

        // Path for the merged output PDF
        const string mergedPath = "merged.pdf";

        // Validate source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both source PDF files are missing.");
            return;
        }

        // Open input streams and output stream inside using blocks for deterministic disposal
        using (FileStream stream1 = File.OpenRead(pdfPath1))
        using (FileStream stream2 = File.OpenRead(pdfPath2))
        using (FileStream outputStream = File.Create(mergedPath))
        {
            // Prepare the array of input streams
            Stream[] inputStreams = new Stream[] { stream1, stream2 };

            // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the PDFs; the result is written to outputStream
            editor.Concatenate(inputStreams, outputStream);
        }

        Console.WriteLine($"Merged PDF saved to '{mergedPath}'.");
    }
}