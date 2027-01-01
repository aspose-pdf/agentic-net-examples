// Concatenate Multiple PDFs Using MemoryStreams
//
// Shows how to load three PDF files into MemoryStream objects, merge them with
// Aspose.Pdf.Facades.PdfFileEditor, and write the combined PDF to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the three source PDF files
        string[] sourcePaths = { "first.pdf", "second.pdf", "third.pdf" };

        // Verify that all source files exist
        foreach (string path in sourcePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Source file not found: {path}");
                return;
            }
        }

        // Load each PDF into a MemoryStream (kept open for concatenation)
        MemoryStream[] sourceStreams = new MemoryStream[sourcePaths.Length];
        for (int i = 0; i < sourcePaths.Length; i++)
        {
            byte[] pdfBytes = File.ReadAllBytes(sourcePaths[i]);
            sourceStreams[i] = new MemoryStream(pdfBytes);
        }

        // Prepare a MemoryStream that will receive the merged PDF
        using (MemoryStream mergedStream = new MemoryStream())
        {
            // PdfFileEditor does NOT implement IDisposable, so it is not wrapped in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the three source streams into the merged stream
            editor.Concatenate(sourceStreams, mergedStream);

            // Reset the position to the beginning before writing out
            mergedStream.Position = 0;

            // Write the merged PDF from the MemoryStream to a physical file
            const string outputPath = "merged.pdf";
            using (FileStream fileOut = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                mergedStream.CopyTo(fileOut);
            }
        }

        // Dispose the source MemoryStreams now that they are no longer needed
        foreach (MemoryStream ms in sourceStreams)
        {
            ms.Dispose();
        }

        Console.WriteLine("Merged PDF saved to 'merged.pdf'.");
    }
}