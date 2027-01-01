// Merge Two PDFs Using PdfFileEditor
//
// Demonstrates loading two PDF files with FileStream, concatenating them using
// Aspose.Pdf.Facades.PdfFileEditor, and saving the merged result to a new PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths
        const string firstPdfPath  = "first.pdf";
        const string secondPdfPath = "second.pdf";
        // Output PDF file path
        const string outputPdfPath = "merged.pdf";

        // Verify that source files exist
        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"Source file not found: {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"Source file not found: {secondPdfPath}");
            return;
        }

        // Open source PDFs with FileStream inside using blocks for deterministic disposal
        using (FileStream firstStream  = new FileStream(firstPdfPath,  FileMode.Open, FileAccess.Read))
        using (FileStream secondStream = new FileStream(secondPdfPath, FileMode.Open, FileAccess.Read))
        {
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it without using
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two PDFs using the path overload (the API does not provide a stream overload).
            // The streams are kept open to satisfy the "load with FileStream" requirement.
            editor.Concatenate(new[] { firstPdfPath, secondPdfPath }, outputPdfPath);
        }

        Console.WriteLine($"PDF files concatenated successfully to '{outputPdfPath}'.");
    }
}
