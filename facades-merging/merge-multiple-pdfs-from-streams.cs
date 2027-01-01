// Merge Multiple PDF Streams into a MemoryStream
//
// Shows how to open several PDF files as read‑only streams, concatenate them using
// Aspose.Pdf.Facades.PdfFileEditor, and obtain the merged document from a MemoryStream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the five source PDF files
        string[] pdfPaths = new string[]
        {
            "doc1.pdf",
            "doc2.pdf",
            "doc3.pdf",
            "doc4.pdf",
            "doc5.pdf"
        };

        // Open each PDF as a read‑only stream and store them in an array
        Stream[] inputStreams = new Stream[pdfPaths.Length];
        for (int i = 0; i < pdfPaths.Length; i++)
        {
            if (!File.Exists(pdfPaths[i]))
            {
                Console.Error.WriteLine($"File not found: {pdfPaths[i]}");
                return;
            }
            inputStreams[i] = File.OpenRead(pdfPaths[i]); // will be disposed later
        }

        // MemoryStream that will receive the merged PDF
        using (MemoryStream outputStream = new MemoryStream())
        {
            // PdfFileEditor does not implement IDisposable, so no using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the input streams into the output stream
            editor.Concatenate(inputStreams, outputStream);

            // Reset the position to the beginning for any further reading
            outputStream.Position = 0;

            // Optional: save the merged PDF to a physical file for verification
            using (FileStream fileOut = new FileStream("merged.pdf", FileMode.Create, FileAccess.Write))
            {
                outputStream.CopyTo(fileOut);
            }
        }

        // Dispose all input streams now that they are no longer needed
        foreach (var stream in inputStreams)
        {
            stream.Dispose();
        }

        Console.WriteLine("Successfully merged the five PDF streams into a MemoryStream.");
    }
}