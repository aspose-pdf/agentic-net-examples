// Add Glossary Bookmark to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a "Glossary" bookmark on page 4, and
// saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we create a plain instance.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Load (bind) the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Create a single Bookmark object for the "Glossary" page (page numbers are 1‑based).
        Bookmark glossaryBookmark = new Bookmark
        {
            Title      = "Glossary",
            PageNumber = 4,          // target page
            Action     = "GoTo"      // required action string for a simple page jump
        };

        // Add the bookmark to the document.  The facade uses CreateBookmarks(Bookmark).
        bookmarkEditor.CreateBookmarks(glossaryBookmark);

        // Save the updated PDF with the new bookmark.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
