// Concatenate Multiple PDFs into a Single Document
//
// Demonstrates merging several PDF files by opening them as streams and using
// Aspose.Pdf.Facades.PdfFileEditor.Concatenate to create a merged PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths – replace with your actual files or streams
        string[] pdfFiles = { "first.pdf", "second.pdf", "third.pdf" };
        const string mergedOutputPath = "merged.pdf";

        // Verify that all source files exist
        foreach (string path in pdfFiles)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Source file not found: {path}");
                return;
            }
        }

        // Open source files as read‑only streams
        FileStream[] sourceStreams = new FileStream[pdfFiles.Length];
        try
        {
            for (int i = 0; i < pdfFiles.Length; i++)
            {
                sourceStreams[i] = new FileStream(pdfFiles[i], FileMode.Open, FileAccess.Read);
            }

            // Create the output stream for the merged PDF
            using (FileStream outputStream = new FileStream(mergedOutputPath, FileMode.Create, FileAccess.Write))
            {
                // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the source streams into the output stream
                editor.Concatenate(sourceStreams, outputStream);
            }

            Console.WriteLine($"PDF files concatenated successfully into '{mergedOutputPath}'.");
        }
        finally
        {
            // Ensure all source streams are closed even if an exception occurs
            foreach (FileStream fs in sourceStreams)
            {
                fs?.Dispose();
            }
        }
    }
}