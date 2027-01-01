// Merge Multiple PDFs Using Streams
//
// Shows how to read PDF files into read‑only streams, concatenate them with
// Aspose.Pdf.Facades.PdfFileEditor, and save the merged document to a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths of the PDF files to concatenate
        string[] pdfPaths = { "first.pdf", "second.pdf", "third.pdf" };

        // Verify that all input files exist
        foreach (var path in pdfPaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                return;
            }
        }

        // Open each PDF as a read‑only FileStream and store them in an array
        Stream[] inputStreams = new Stream[pdfPaths.Length];
        try
        {
            for (int i = 0; i < pdfPaths.Length; i++)
            {
                inputStreams[i] = new FileStream(pdfPaths[i], FileMode.Open, FileAccess.Read);
            }

            // Create the output stream for the merged PDF
            using (FileStream outputStream = new FileStream("merged.pdf", FileMode.Create, FileAccess.Write))
            {
                // PdfFileEditor does NOT implement IDisposable; instantiate directly
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the input streams into the output stream
                editor.Concatenate(inputStreams, outputStream);
            }

            Console.WriteLine("PDF files concatenated successfully to 'merged.pdf'.");
        }
        finally
        {
            // Ensure all input streams are properly disposed
            foreach (var stream in inputStreams)
            {
                stream?.Dispose();
            }
        }
    }
}