// Concatenate PDF Streams and Save Merged PDF
//
// Demonstrates how to merge multiple PDF files by loading them into memory streams and using
// Aspose.Pdf.Facades.PdfFileEditor.Concatenate to produce a single merged PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    // Concatenates an array of PDF streams into a single PDF written to the output stream.
    // Uses Aspose.Pdf.Facades.PdfFileEditor which does NOT implement IDisposable.
    static void ConcatenatePdfStreams(Stream[] sourcePdfStreams, Stream outputPdfStream)
    {
        // Create the editor (no using block needed).
        PdfFileEditor editor = new PdfFileEditor();

        // The Concatenate method accepts an array of input streams and an output stream.
        // It reads each source PDF from the provided streams and writes the merged PDF to the output stream.
        editor.Concatenate(sourcePdfStreams, outputPdfStream);
    }

    static void Main()
    {
        // Example PDF file paths to be concatenated.
        string[] pdfPaths = { "first.pdf", "second.pdf", "third.pdf" };
        // Validate that all source files exist.
        foreach (string path in pdfPaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Source file not found: {path}");
                return;
            }
        }

        // Load each PDF file into a MemoryStream.
        // Using blocks ensure the file streams are disposed promptly.
        MemoryStream[] sourceStreams = new MemoryStream[pdfPaths.Length];
        try
        {
            for (int i = 0; i < pdfPaths.Length; i++)
            {
                using (FileStream fs = File.OpenRead(pdfPaths[i]))
                {
                    // Copy file content into a MemoryStream that will stay open for concatenation.
                    sourceStreams[i] = new MemoryStream();
                    fs.CopyTo(sourceStreams[i]);
                    sourceStreams[i].Position = 0; // Reset position for reading.
                }
            }

            // Prepare the output stream where the merged PDF will be written.
            using (FileStream outputFile = File.Create("merged.pdf"))
            {
                // Call the concatenation helper.
                ConcatenatePdfStreams(sourceStreams, outputFile);
                // Ensure all data is flushed to the file.
                outputFile.Flush();
            }

            Console.WriteLine("PDF files have been successfully concatenated into 'merged.pdf'.");
        }
        finally
        {
            // Dispose all MemoryStreams used for the source PDFs.
            foreach (var ms in sourceStreams)
            {
                ms?.Dispose();
            }
        }
    }
}