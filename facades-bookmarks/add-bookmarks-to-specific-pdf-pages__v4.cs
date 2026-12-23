// Add Bookmarks to Specific PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating bookmarks for pages 4‑6 with custom
// titles, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Load and bind the source PDF.
        bookmarkEditor.BindPdf(inputPath);

        // Create bookmarks for pages 4, 5 and 6.
        bookmarkEditor.CreateBookmarkOfPage("Segment A", 4);
        bookmarkEditor.CreateBookmarkOfPage("Segment B", 5);
        bookmarkEditor.CreateBookmarkOfPage("Segment C", 6);

        // Save the PDF with the new bookmarks.
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
