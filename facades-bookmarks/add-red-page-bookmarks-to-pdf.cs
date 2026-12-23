// Add Red Page Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bookmark for each page using a red
// color and default style, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using System.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so a plain instance is sufficient
        var bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF document
        bookmarkEditor.BindPdf(inputPath);

        // Create a bookmark for each page with red color and no style (no bold, no italic)
        // The overload CreateBookmarks(Color, bool boldFlag, bool italicFlag) generates
        // page‑level bookmarks for the whole document.
        bookmarkEditor.CreateBookmarks(System.Drawing.Color.Red, false, false);

        // Save the PDF with the newly added bookmarks
        bookmarkEditor.Save(outputPath);
        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
