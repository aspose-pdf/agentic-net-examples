// Add Hierarchical Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a top‑level bookmark and a child
// bookmark, and saving the updated document.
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
        const string outputPath = "output_bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does not implement IDisposable, so we manage it manually.
            var bookmarkEditor = new PdfBookmarkEditor();

            // Bind the source PDF.
            bookmarkEditor.BindPdf(inputPath);

            // Create the parent bookmark "Chapter Z" on page 1.
            var parentBookmark = new Bookmark
            {
                Title = "Chapter Z",
                PageNumber = 1,
                Level = 0,               // top‑level bookmark
                Action = "GoTo"        // required for a navigation bookmark
            };
            bookmarkEditor.CreateBookmarks(parentBookmark);

            // Create the child bookmark "Section Z1" also on page 1.
            var childBookmark = new Bookmark
            {
                Title = "Section Z1",
                PageNumber = 1,
                Level = 1,               // one level deeper than the parent
                Action = "GoTo"
            };
            bookmarkEditor.CreateBookmarks(childBookmark);

            // Save the modified PDF.
            bookmarkEditor.Save(outputPath);
            bookmarkEditor.Close();

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
