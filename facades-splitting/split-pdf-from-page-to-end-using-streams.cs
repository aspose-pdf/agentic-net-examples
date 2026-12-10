// Split PDF from Specific Page to End Using Streams
//
// Demonstrates how to split a PDF starting at a given page and write the result to another stream
// using Aspose.Pdf's PdfFileEditor.SplitToEnd method.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "source.pdf";   // PDF to split
        const string outputPath = "split_part.pdf"; // Resulting PDF (from startPage to end)
        const int startPage = 3; // Page number (1‑based) from which to start the split

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Open the source PDF as a read‑only stream
            using (FileStream inputStream = File.OpenRead(inputPath))
            // Create the destination stream (file or memory)
            using (FileStream outputStream = File.Create(outputPath))
            {
                // PdfFileEditor does NOT implement IDisposable – instantiate normally
                PdfFileEditor editor = new PdfFileEditor();

                // Split from startPage to the end of the document and write to outputStream
                editor.SplitToEnd(inputStream, startPage, outputStream);

                // Ensure all data is flushed to the output file
                outputStream.Flush();
            }

            Console.WriteLine($"PDF split completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split: {ex.Message}");
        }
    }
}