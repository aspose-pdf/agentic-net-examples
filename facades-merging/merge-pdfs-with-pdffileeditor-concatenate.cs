// Merge PDFs from Streams using PdfFileEditor
//
// Shows how to concatenate two PDF files by passing them as read‑only streams to
// Aspose.Pdf.Facades.PdfFileEditor and writing the merged output to a FileStream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string mergedPath = "merged.pdf";

        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input files not found.");
            return;
        }

        // Open the source PDFs as read‑only streams and the destination as a write stream
        using (FileStream stream1 = new FileStream(pdfPath1, FileMode.Open, FileAccess.Read))
        using (FileStream stream2 = new FileStream(pdfPath2, FileMode.Open, FileAccess.Read))
        using (FileStream outStream = new FileStream(mergedPath, FileMode.Create, FileAccess.Write))
        {
            // PdfFileEditor does not implement IDisposable, so it is instantiated without a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two input streams into the output stream
            editor.Concatenate(new Stream[] { stream1, stream2 }, outStream);
        }

        Console.WriteLine($"Merged PDF saved to '{mergedPath}'.");
    }
}