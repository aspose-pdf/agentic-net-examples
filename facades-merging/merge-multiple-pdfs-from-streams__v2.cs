// Merge Multiple PDFs Using Streams
//
// Shows how to open several PDF files as read‑only streams, concatenate them with
// Aspose.Pdf.Facades.PdfFileEditor, and write the merged result to a MemoryStream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths of the PDF files to merge
        string[] pdfPaths = { "file1.pdf", "file2.pdf", "file3.pdf" };

        // Verify that all input files exist
        foreach (var path in pdfPaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // Open each PDF as a read‑only stream and store them in an array
        Stream[] inputStreams = new Stream[pdfPaths.Length];
        try
        {
            for (int i = 0; i < pdfPaths.Length; i++)
            {
                // Keep the stream open until concatenation is finished
                inputStreams[i] = File.OpenRead(pdfPaths[i]);
            }

            // MemoryStream that will receive the merged PDF
            using (MemoryStream mergedStream = new MemoryStream())
            {
                // PdfFileEditor does NOT implement IDisposable; instantiate normally
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the input streams into the output MemoryStream
                editor.Concatenate(inputStreams, mergedStream);

                // Reset position for any subsequent reads
                mergedStream.Position = 0;

                // Example: write the merged PDF to a physical file (optional)
                File.WriteAllBytes("merged.pdf", mergedStream.ToArray());

                Console.WriteLine("PDF files merged successfully into a MemoryStream.");
            }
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