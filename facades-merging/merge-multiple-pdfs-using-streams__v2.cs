using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths of the PDF files to be merged
        string[] inputFiles = { "first.pdf", "second.pdf", "third.pdf" };
        // Path for the merged output PDF
        string outputFile = "merged.pdf";

        // Verify that all input files exist before proceeding
        foreach (var path in inputFiles)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // Create an array to hold the opened input streams
        Stream[] inputStreams = new Stream[inputFiles.Length];
        try
        {
            // Open each input PDF as a read‑only FileStream
            for (int i = 0; i < inputFiles.Length; i++)
            {
                inputStreams[i] = new FileStream(inputFiles[i], FileMode.Open, FileAccess.Read);
            }

            // Open the output stream where the merged PDF will be written
            using (FileStream outputStream = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
            {
                // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the input PDF streams into the output stream
                editor.Concatenate(inputStreams, outputStream);
            }

            Console.WriteLine($"Merged PDF saved to '{outputFile}'.");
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