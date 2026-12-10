// Merge Multiple PDFs from Streams using PdfFileEditor
//
// Shows how to load PDF files as read‑only streams, concatenate them with
// Aspose.Pdf.Facades.PdfFileEditor, and write the merged result using a MemoryStream.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the PDF files to be merged
        string[] pdfPaths = { "first.pdf", "second.pdf", "third.pdf" };

        // Verify that all input files exist before proceeding
        foreach (var path in pdfPaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                return;
            }
        }

        // Open each PDF as a read‑only FileStream; using blocks ensure deterministic disposal
        Stream[] inputStreams = new Stream[pdfPaths.Length];
        try
        {
            for (int i = 0; i < pdfPaths.Length; i++)
            {
                inputStreams[i] = new FileStream(pdfPaths[i], FileMode.Open, FileAccess.Read);
            }

            // MemoryStream will receive the merged PDF content
            using (MemoryStream outputStream = new MemoryStream())
            {
                // PdfFileEditor does NOT implement IDisposable; instantiate directly
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the input streams into the output MemoryStream using the array overload
                editor.Concatenate(inputStreams, outputStream);

                // Reset the position so the stream can be read from the beginning
                outputStream.Position = 0;

                // Example: write the merged PDF from the MemoryStream to a physical file
                using (FileStream fileOut = new FileStream("merged.pdf", FileMode.Create, FileAccess.Write))
                {
                    outputStream.CopyTo(fileOut);
                }

                Console.WriteLine("PDF files merged successfully into 'merged.pdf'.");
            }
        }
        finally
        {
            // Ensure all input streams are closed even if an exception occurs
            foreach (var s in inputStreams)
            {
                s?.Dispose();
            }
        }
    }
}