// Merge Multiple PDFs Using Streams
//
// Shows how to open PDF files as read‑only streams, concatenate them with
// Aspose.Pdf.Facades.PdfFileEditor, and save the merged document to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths
        string[] pdfPaths = { "input1.pdf", "input2.pdf", "input3.pdf" };

        // Validate that all input files exist
        foreach (string path in pdfPaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                return;
            }
        }

        // Open each PDF as a read‑only FileStream and store in an array
        Stream[] sourceStreams = new Stream[pdfPaths.Length];
        try
        {
            for (int i = 0; i < pdfPaths.Length; i++)
            {
                sourceStreams[i] = new FileStream(pdfPaths[i], FileMode.Open, FileAccess.Read);
            }

            // Prepare the output stream where the concatenated PDF will be written
            using (FileStream outputStream = new FileStream("merged.pdf", FileMode.Create, FileAccess.Write))
            {
                // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the input streams into the output stream
                editor.Concatenate(sourceStreams, outputStream);
            }

            Console.WriteLine("PDF files have been concatenated into 'merged.pdf'.");
        }
        finally
        {
            // Ensure all input streams are closed even if an exception occurs
            foreach (Stream s in sourceStreams)
            {
                s?.Dispose();
            }
        }
    }
}