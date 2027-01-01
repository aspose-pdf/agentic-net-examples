// Merge PDFs in Memory Using PdfFileEditor
//
// Shows how to load PDF files into MemoryStream objects, concatenate them with
// Aspose.Pdf.Facades.PdfFileEditor, and keep the merged PDF entirely in memory.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to source PDF files
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";

        // Verify that source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or more input PDF files were not found.");
            return;
        }

        // Load each PDF into a MemoryStream (will be used as input streams)
        using (MemoryStream sourceStream1 = new MemoryStream(File.ReadAllBytes(pdfPath1)))
        using (MemoryStream sourceStream2 = new MemoryStream(File.ReadAllBytes(pdfPath2)))
        {
            // Prepare an output MemoryStream to hold the merged PDF
            MemoryStream mergedStream = new MemoryStream();

            // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the PDFs using the input streams and write the result to the output stream
            editor.Concatenate(new Stream[] { sourceStream1, sourceStream2 }, mergedStream);

            // Reset the position of the output stream so it can be read from the beginning
            mergedStream.Position = 0;

            // (Optional) Save the merged PDF to a file for verification
            File.WriteAllBytes("merged.pdf", mergedStream.ToArray());

            // At this point, mergedStream contains the merged PDF entirely in memory
            // It can be passed to other APIs, sent over a network, etc.
        }
    }
}