// Concatenate PDFs from Streams using PdfFileEditor
//
// Demonstrates how to merge two PDF files by passing their FileStreams to PdfFileEditor.Concatenate
// and outputting the result to a MemoryStream (and optionally a file). All streams are properly
// disposed.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths
        const string firstPdfPath  = "first.pdf";
        const string secondPdfPath = "second.pdf";

        // Verify that both input files exist
        if (!File.Exists(firstPdfPath) || !File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so do NOT wrap it in a using block
        PdfFileEditor editor = new PdfFileEditor();

        // Open the input files as streams and create an output MemoryStream.
        // Using statements ensure all streams are closed/disposed after the block.
        using (FileStream firstStream  = File.OpenRead(firstPdfPath))
        using (FileStream secondStream = File.OpenRead(secondPdfPath))
        using (MemoryStream outputStream = new MemoryStream())
        {
            // Concatenate the two PDF streams into the output memory stream
            editor.Concatenate(new Stream[] { firstStream, secondStream }, outputStream);

            // Optionally, write the concatenated PDF to a physical file for verification
            File.WriteAllBytes("merged.pdf", outputStream.ToArray());
        }

        // No further cleanup required for PdfFileEditor
        Console.WriteLine("PDF concatenation completed successfully.");
    }
}