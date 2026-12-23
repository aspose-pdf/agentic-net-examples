// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bookmark titled "Analysis" on page
// 14, and saving the updated document.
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

        // PdfBookmarkEditor does not implement IDisposable, instantiate directly.
        var bookmarkEditor = new PdfBookmarkEditor();
        // Bind the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Create a new bookmark titled "Analysis" that points to page 14 (1‑based).
        var bookmark = new Bookmark
        {
            Title = "Analysis",
            PageNumber = 14,          // correct property for the facade Bookmark
            Action = "GoTo"          // required action string for a navigation bookmark
        };

        // Add the bookmark using the correct facade method.
        bookmarkEditor.CreateBookmarks(bookmark);

        // Save the modified PDF to a new file.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}