// Merge Multiple PDFs Using PdfFileEditor and MemoryStream
//
// Demonstrates how to concatenate three PDF files by feeding their streams to
// PdfFileEditor.Concatenate, storing the result in a MemoryStream, and saving the merged document
// to disk.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the source PDF files
        string pdfPath1 = "file1.pdf";
        string pdfPath2 = "file2.pdf";
        string pdfPath3 = "file3.pdf";

        // Verify that all source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2) || !File.Exists(pdfPath3))
        {
            Console.Error.WriteLine("One or more input PDF files were not found.");
            return;
        }

        // Open the source PDFs as read‑only streams and prepare an output MemoryStream
        using (FileStream stream1 = File.OpenRead(pdfPath1))
        using (FileStream stream2 = File.OpenRead(pdfPath2))
        using (FileStream stream3 = File.OpenRead(pdfPath3))
        using (MemoryStream mergedStream = new MemoryStream())
        {
            // PdfFileEditor does not implement IDisposable, so it is not wrapped in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the three input streams into the MemoryStream
            editor.Concatenate(new Stream[] { stream1, stream2, stream3 }, mergedStream);

            // Reset the position of the MemoryStream before reading its contents
            mergedStream.Position = 0;

            // Write the merged PDF from the MemoryStream to a physical file
            string outputPath = "merged.pdf";
            using (FileStream fileOut = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                mergedStream.CopyTo(fileOut);
            }

            Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
        }
    }
}