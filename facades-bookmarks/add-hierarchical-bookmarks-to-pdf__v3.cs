// Add Hierarchical Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, building a parent bookmark with nested child
// bookmarks, and saving the modified document.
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
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we manage its lifetime manually.
        var bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Build the bookmark hierarchy using the facade Bookmark class.
        var parent = new Bookmark
        {
            Title = "Parent Bookmark",
            PageNumber = 1,
            Level = 0
        };

        var child1 = new Bookmark
        {
            Title = "Child 1",
            PageNumber = 2,
            Level = 1
        };
        var child1_1 = new Bookmark
        {
            Title = "Child 1.1",
            PageNumber = 3,
            Level = 2
        };
        child1.ChildItems.Add(child1_1);

        var child2 = new Bookmark
        {
            Title = "Child 2",
            PageNumber = 4,
            Level = 1
        };
        var child2_1 = new Bookmark
        {
            Title = "Child 2.1",
            PageNumber = 5,
            Level = 2
        };
        child2.ChildItems.Add(child2_1);

        // Attach children to the parent.
        parent.ChildItems.Add(child1);
        parent.ChildItems.Add(child2);

        // Create the bookmarks in the PDF.
        bookmarkEditor.CreateBookmarks(parent);

        // Save the modified PDF.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
