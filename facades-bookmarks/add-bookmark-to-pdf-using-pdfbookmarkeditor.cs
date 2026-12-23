// Add Bookmark to PDF Page with PdfBookmarkEditor
//
// Demonstrates loading a PDF, creating a bookmark titled "Chapter 1" on page 5 using
// PdfBookmarkEditor, and saving the updated document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, but we must close it explicitly.
        var bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Correct method to create a single bookmark on a specific page.
        bookmarkEditor.CreateBookmarkOfPage("Chapter 1", 5);

        // Save the updated PDF.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
