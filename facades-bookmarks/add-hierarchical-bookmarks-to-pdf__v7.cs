// Add Hierarchical Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a parent bookmark with three child
// bookmarks, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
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

        // PdfBookmarkEditor does NOT implement IDisposable, so we use a plain instance.
        var bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Create a parent bookmark that points to page 1.
        Bookmark parent = new Bookmark
        {
            Title = "Parent Bookmark",
            PageNumber = 1,
            Action = "GoTo" // Facade expects the action name as a string.
        };

        // Create three child bookmarks pointing to pages 2, 3 and 4.
        Bookmark child1 = new Bookmark { Title = "Child Bookmark 1", PageNumber = 2, Action = "GoTo" };
        Bookmark child2 = new Bookmark { Title = "Child Bookmark 2", PageNumber = 3, Action = "GoTo" };
        Bookmark child3 = new Bookmark { Title = "Child Bookmark 3", PageNumber = 4, Action = "GoTo" };

        // Attach children to the parent. ChildItems is a Bookmarks collection.
        parent.ChildItems.Add(child1);
        parent.ChildItems.Add(child2);
        parent.ChildItems.Add(child3);

        // Add the whole hierarchy to the PDF. CreateBookmarks accepts a SINGLE Bookmark.
        bookmarkEditor.CreateBookmarks(parent);

        // Save the updated PDF.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
