// Split PDF from Page 25 to End Using PdfFileEditor
//
// Demonstrates how to extract pages 25 through the end of a PDF document and save them to a new
// file using Aspose.Pdf.Facades.PdfFileEditor.SplitToEnd with stream handling.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "remaining_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF as a read‑only stream
        using (FileStream sourceStream = File.OpenRead(inputPath))
        // Create the destination stream where the split pages will be written
        using (FileStream destStream = File.Create(outputPath))
        {
            // PdfFileEditor does NOT implement IDisposable – instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Pages are 1‑based; start at page 25 and extract to the end of the document
            editor.SplitToEnd(sourceStream, 25, destStream);
        }

        Console.WriteLine($"Pages 25‑end saved to '{outputPath}'.");
    }
}