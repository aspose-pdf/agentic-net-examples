// Split PDF from Page 40 to End
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileEditor.SplitToEnd to extract pages starting at page
// 40 and save them as a new PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "input.pdf";
        const string outputPath = "segment_from_40.pdf";
        const int startPage = 40; // start splitting at page 40 (1‑based index)

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate directly.
            PdfFileEditor editor = new PdfFileEditor();

            // Split from the specified start page to the end of the document.
            editor.SplitToEnd(sourcePath, startPage, outputPath);

            Console.WriteLine($"Segment saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split: {ex.Message}");
        }
    }
}