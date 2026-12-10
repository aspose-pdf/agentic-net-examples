// Concatenate Multiple PDFs from Streams
//
// Shows how to merge three PDF files by opening each as a stream, using
// Aspose.Pdf.Facades.PdfFileEditor.Concatenate, and writing the combined document to a new PDF
// file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths – adjust as needed
        string[] pdfFiles = { "file1.pdf", "file2.pdf", "file3.pdf" };

        // Verify that all source files exist before proceeding
        foreach (string path in pdfFiles)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Source file not found: {path}");
                return;
            }
        }

        // Prepare an array of input streams; they must stay open during concatenation
        Stream[] inputStreams = new Stream[pdfFiles.Length];
        try
        {
            for (int i = 0; i < pdfFiles.Length; i++)
            {
                inputStreams[i] = new FileStream(pdfFiles[i], FileMode.Open, FileAccess.Read);
            }

            // Output stream for the merged PDF
            using (FileStream outputStream = new FileStream("merged.pdf", FileMode.Create, FileAccess.Write))
            {
                // PdfFileEditor does NOT implement IDisposable – instantiate normally
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the three PDF streams into the output stream
                editor.Concatenate(inputStreams, outputStream);
            }
        }
        finally
        {
            // Ensure all input streams are closed even if an exception occurs
            foreach (Stream s in inputStreams)
            {
                s?.Dispose();
            }
        }

        Console.WriteLine("PDF files have been concatenated into 'merged.pdf'.");
    }
}