// Merge Multiple PDFs Using Streams with PdfFileEditor
//
// Shows how to open several PDF files as read‑only streams, concatenate them with
// Aspose.Pdf.Facades.PdfFileEditor, and write the merged PDF to a FileStream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths – adjust as needed
        string[] pdfPaths = { "first.pdf", "second.pdf", "third.pdf" };

        // Verify that all input files exist
        foreach (string path in pdfPaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // Open each PDF as a read‑only FileStream and store in an array
        Stream[] pdfStreams = new Stream[pdfPaths.Length];
        for (int i = 0; i < pdfPaths.Length; i++)
        {
            pdfStreams[i] = File.OpenRead(pdfPaths[i]);
        }

        // Prepare the output FileStream where the merged PDF will be written
        using (FileStream outputStream = new FileStream("merged.pdf", FileMode.Create, FileAccess.Write))
        {
            // PdfFileEditor does NOT implement IDisposable – instantiate normally
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the input streams into the output stream
            editor.Concatenate(pdfStreams, outputStream);
        }

        // Dispose the input streams after concatenation is complete
        foreach (Stream s in pdfStreams)
        {
            s.Dispose();
        }

        Console.WriteLine("PDF files have been merged into 'merged.pdf'.");
    }
}