// Remove All Bookmarks from a PDF
//
// Shows how to bind a PDF with PdfBookmarkEditor, delete every bookmark, and save the cleaned file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so no using block is required.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the PDF file to the editor.
        bookmarkEditor.BindPdf(inputPath);

        // Delete all existing bookmarks.
        bookmarkEditor.DeleteBookmarks();

        // Save the PDF without bookmarks.
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmarks removed. Saved to '{outputPath}'.");
    }
}