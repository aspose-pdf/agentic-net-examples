// Merge PDFs from MemoryStreams using PdfFileEditor
//
// Demonstrates how to load two PDF files into MemoryStream objects, concatenate them with
// Aspose.Pdf.Facades.PdfFileEditor, and obtain the merged PDF in another MemoryStream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the source PDF files
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";

        // Verify that both source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both source PDF files were not found.");
            return;
        }

        // Load the PDFs into memory streams
        using (MemoryStream sourceStream1 = new MemoryStream(File.ReadAllBytes(pdfPath1)))
        using (MemoryStream sourceStream2 = new MemoryStream(File.ReadAllBytes(pdfPath2)))
        // Prepare an output memory stream to hold the merged result
        using (MemoryStream mergedStream = new MemoryStream())
        {
            // PdfFileEditor does NOT implement IDisposable, so it is not wrapped in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two source streams into the output stream
            editor.Concatenate(new Stream[] { sourceStream1, sourceStream2 }, mergedStream);

            // Reset the position of the output stream for downstream consumption
            mergedStream.Position = 0;

            // (Optional) Save the merged PDF to disk for verification
            File.WriteAllBytes("merged.pdf", mergedStream.ToArray());

            // At this point 'mergedStream' contains the merged PDF and can be returned,
            // sent over a network, or processed further.
        }
    }
}