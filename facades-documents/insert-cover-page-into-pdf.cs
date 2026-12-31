// Insert Cover Page into PDF using PdfFileEditor
//
// Demonstrates how to prepend a cover PDF to an existing document by using PdfFileEditor.Insert and
// retrieving the cover's page count with Document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string coverPath = "cover.pdf";
        const string mainPath = "main.pdf";
        const string outputPath = "merged_with_cover.pdf";

        // Verify that the source PDFs exist
        if (!File.Exists(coverPath))
        {
            Console.Error.WriteLine($"Cover file not found: {coverPath}");
            return;
        }
        if (!File.Exists(mainPath))
        {
            Console.Error.WriteLine($"Main file not found: {mainPath}");
            return;
        }

        // Determine how many pages the cover PDF has (needed for the range overload)
        int coverPageCount;
        using (var coverDoc = new Document(coverPath))
        {
            coverPageCount = coverDoc.Pages.Count;
        }

        // PdfFileEditor does NOT implement IDisposable; do not wrap in a using block
        var editor = new PdfFileEditor();

        // Insert the cover PDF at the beginning of the main PDF.
        // Overload signature: Insert(string targetFile, int insertLocation, string sourceFile,
        //                           int startPage, int endPage, string outputFile)
        // insertLocation is 1‑based, so 1 means "before the first page".
        bool success = editor.Insert(mainPath, 1, coverPath, 1, coverPageCount, outputPath);

        if (success)
            Console.WriteLine($"Cover page inserted successfully. Output saved to '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to insert cover page.");
    }
}
