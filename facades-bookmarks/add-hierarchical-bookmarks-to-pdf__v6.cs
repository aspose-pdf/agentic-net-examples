// Add Hierarchical Bookmarks to PDF using PdfBookmarkEditor
//
// Shows how to load a PDF with PdfBookmarkEditor, create a parent bookmark with three child
// bookmarks on subsequent pages, and save the modified document.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly
        var bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF file to the editor
        bookmarkEditor.BindPdf(inputPath);

        // Build the bookmark hierarchy using the facade Bookmark class
        var parent = new Bookmark
        {
            Title = "Main",
            PageNumber = 1,
            Action = "GoTo" // required for a navigation bookmark
        };

        var child2 = new Bookmark { Title = "Page 2", PageNumber = 2, Action = "GoTo" };
        var child3 = new Bookmark { Title = "Page 3", PageNumber = 3, Action = "GoTo" };
        var child4 = new Bookmark { Title = "Page 4", PageNumber = 4, Action = "GoTo" };

        // Add child bookmarks via the ChildItems collection
        parent.ChildItems.Add(child2);
        parent.ChildItems.Add(child3);
        parent.ChildItems.Add(child4);

        // Insert the constructed hierarchy into the PDF
        bookmarkEditor.CreateBookmarks(parent);

        // Save the modified PDF
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"PDF with bookmarks saved to '{outputPath}'.");
    }
}
