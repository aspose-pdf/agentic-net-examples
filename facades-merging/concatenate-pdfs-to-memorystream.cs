// Concatenate Two PDFs Using PdfFileEditor
//
// Shows how to load two PDF files via FileStream, merge them with Aspose.Pdf.Facades.PdfFileEditor,
// and obtain the combined document in a MemoryStream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string firstPdfPath  = "first.pdf";
        const string secondPdfPath = "second.pdf";

        // Verify that both source files exist.
        if (!File.Exists(firstPdfPath) || !File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Open the source PDFs via FileStream inside using blocks for deterministic disposal.
        using (FileStream firstStream  = new FileStream(firstPdfPath,  FileMode.Open, FileAccess.Read))
        using (FileStream secondStream = new FileStream(secondPdfPath, FileMode.Open, FileAccess.Read))
        // Prepare a MemoryStream that will receive the concatenated result.
        using (MemoryStream resultStream = new MemoryStream())
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block.
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two input streams into the output MemoryStream.
            // The Concatenate method accepts an array of input streams and a single output stream.
            editor.Concatenate(new Stream[] { firstStream, secondStream }, resultStream);

            // Reset the position of the MemoryStream so it can be read from the beginning.
            resultStream.Position = 0;

            // At this point, resultStream contains the merged PDF and can be passed to further processing,
            // e.g., loading into an Aspose.Pdf.Document, sending over a network, etc.
            Console.WriteLine($"Concatenation complete. Result size: {resultStream.Length} bytes.");
        }
    }
}