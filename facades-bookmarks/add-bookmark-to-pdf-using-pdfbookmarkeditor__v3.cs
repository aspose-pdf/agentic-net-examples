// Add a Cover Bookmark to a PDF using PdfBookmarkEditor
//
// Shows how to load a PDF with PdfBookmarkEditor, create a bookmark titled "Cover" on the first
// page, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // Bookmark class lives in the core namespace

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

        // PdfBookmarkEditor does not implement IDisposable, so we manage its lifetime manually.
        var bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Create a single bookmark that points to the first page.
        var coverBookmark = new Bookmark
        {
            Title = "Cover",
            PageNumber = 1,
            Action = "GoTo" // optional – default action for a page bookmark
        };
        // The facade uses CreateBookmarks(Bookmark) to add a bookmark.
        bookmarkEditor.CreateBookmarks(coverBookmark);

        // Save the modified PDF.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
