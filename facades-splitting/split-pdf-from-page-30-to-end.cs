// Split PDF from Page 30 to End Using Streams
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor.SplitToEnd with input and output streams
// to extract pages 30 through the end of a PDF and save them as a new document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";   // source PDF
        const string outputPath = "trailing_pages.pdf"; // pages 30..end will be saved here

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Open the source PDF as a read‑only stream
            using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            // Create the destination stream for the split part
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                // PdfFileEditor does NOT implement IDisposable, so we do NOT wrap it in a using block
                PdfFileEditor editor = new PdfFileEditor();

                // Split from page 30 to the end of the document and write the result to outputStream
                editor.SplitToEnd(inputStream, 30, outputStream);
            }

            Console.WriteLine($"Pages 30 to end have been saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split operation: {ex.Message}");
        }
    }
}