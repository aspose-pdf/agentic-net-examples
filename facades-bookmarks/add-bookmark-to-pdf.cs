// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Shows how to bind an existing PDF, create a page bookmark, and save the updated file with
// Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "updated.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfContentEditor does not provide bookmark manipulation methods.
        // Use PdfBookmarkEditor to create and save a bookmark.
        var bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(sourcePath);

        // Create a bookmark that points to page 1 (page numbers are 1‑based).
        // The method is CreateBookmarkOfPage, not AddBookmark.
        bookmarkEditor.CreateBookmarkOfPage("Start of Document", 1);

        // Save the updated PDF with the new bookmark.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
