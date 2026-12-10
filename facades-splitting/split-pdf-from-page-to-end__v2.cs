// Split PDF from Specific Page to End
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor.SplitToEnd to extract pages starting at a given
// page number and save them as a new PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "remaining_pages.pdf";
        const int startPage = 20; // Aspose.Pdf uses 1‑based page indexing; start at page 20 (inclusive)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable; instantiate normally
            PdfFileEditor editor = new PdfFileEditor();

            // Split from startPage to the end of the document and save the result
            editor.SplitToEnd(inputPath, startPage, outputPath);

            Console.WriteLine($"Pages {startPage} to end saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split: {ex.Message}");
        }
    }
}