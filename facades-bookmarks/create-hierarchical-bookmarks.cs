// Add Hierarchical Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a parent bookmark with child and
// sub‑child items, and saving the updated document.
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

        // PdfBookmarkEditor does not implement IDisposable.
        var editor = new PdfBookmarkEditor();
        editor.BindPdf(inputPath);

        // Build the bookmark hierarchy using the facade Bookmark class.
        var parent = new Bookmark
        {
            Title = "Parent Bookmark",
            PageNumber = 1,
            Action = "GoTo"
        };

        var child1 = new Bookmark
        {
            Title = "Child 1",
            PageNumber = 2,
            Action = "GoTo"
        };
        var child1Sub1 = new Bookmark
        {
            Title = "Child 1 - Sub 1",
            PageNumber = 3,
            Action = "GoTo"
        };
        var child1Sub2 = new Bookmark
        {
            Title = "Child 1 - Sub 2",
            PageNumber = 4,
            Action = "GoTo"
        };
        child1.ChildItems.Add(child1Sub1);
        child1.ChildItems.Add(child1Sub2);

        var child2 = new Bookmark
        {
            Title = "Child 2",
            PageNumber = 5,
            Action = "GoTo"
        };
        var child2Sub1 = new Bookmark
        {
            Title = "Child 2 - Sub 1",
            PageNumber = 6,
            Action = "GoTo"
        };
        var child2Sub2 = new Bookmark
        {
            Title = "Child 2 - Sub 2",
            PageNumber = 7,
            Action = "GoTo"
        };
        child2.ChildItems.Add(child2Sub1);
        child2.ChildItems.Add(child2Sub2);

        // Attach children to the parent bookmark.
        parent.ChildItems.Add(child1);
        parent.ChildItems.Add(child2);

        // Add the whole hierarchy to the PDF.
        editor.CreateBookmarks(parent);

        // Save the modified PDF.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
