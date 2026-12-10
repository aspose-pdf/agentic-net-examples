// Merge PDFs from MemoryStreams using PdfFileEditor
//
// Shows how to load two PDF files into MemoryStream objects, concatenate them with
// Aspose.Pdf.Facades.PdfFileEditor, and write the merged PDF to a stream or file.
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
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";

        // Verify that both source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both source PDF files were not found.");
            return;
        }

        // Load each PDF into a MemoryStream
        MemoryStream ms1 = new MemoryStream(File.ReadAllBytes(pdfPath1));
        MemoryStream ms2 = new MemoryStream(File.ReadAllBytes(pdfPath2));

        // Ensure the streams are positioned at the beginning
        ms1.Position = 0;
        ms2.Position = 0;

        // Prepare a MemoryStream to receive the merged result
        MemoryStream mergedStream = new MemoryStream();

        // PdfFileEditor does NOT implement IDisposable; instantiate directly
        PdfFileEditor editor = new PdfFileEditor();

        // Concatenate the two input streams into the output stream
        editor.Concatenate(new Stream[] { ms1, ms2 }, mergedStream);

        // Reset the position of the merged stream for further consumption
        mergedStream.Position = 0;

        // Optional: write the merged PDF to a physical file for verification
        const string outputPath = "merged.pdf";
        using (FileStream fileOut = File.Create(outputPath))
        {
            mergedStream.CopyTo(fileOut);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}