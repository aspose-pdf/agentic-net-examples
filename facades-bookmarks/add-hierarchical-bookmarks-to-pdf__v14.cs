// Add Hierarchical Bookmarks to PDF
//
// Shows how to load a PDF with PdfBookmarkEditor, create a parent bookmark and a child bookmark,
// attach them, and save the updated document.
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
        const string outputPath = "output.pdf";

        // Ensure the source PDF exists – create a minimal placeholder if it does not.
        if (!File.Exists(inputPath))
        {
            using var placeholder = new Document();
            placeholder.Pages.Add();
            placeholder.Save(inputPath);
        }

        // Create the bookmark editor (it does not implement IDisposable).
        var bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF document to the editor.
        bookmarkEditor.BindPdf(inputPath);

        // Build the bookmark hierarchy.
        var parent = new Bookmark
        {
            Title = "Chapter 8",
            PageNumber = 3,   // 1‑based page number
            Level = 0         // top‑level
        };

        var child = new Bookmark
        {
            Title = "Section 8.1",
            PageNumber = 4,
            Level = 1         // one level deeper than the parent
        };

        // Attach the child to the parent.
        parent.ChildItems.Add(child);

        // Add the hierarchy to the PDF.
        bookmarkEditor.CreateBookmarks(parent);

        // Save the modified PDF with the new bookmark hierarchy.
        bookmarkEditor.Save(outputPath);

        // Release internal resources.
        bookmarkEditor.Close();
    }
}
