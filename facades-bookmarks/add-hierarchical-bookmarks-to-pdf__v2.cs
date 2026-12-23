// Add Hierarchical Bookmarks to PDF with PdfBookmarkEditor
//
// Shows how to load a PDF, create a parent bookmark with child section bookmarks, and save the
// document using Aspose.Pdf's PdfBookmarkEditor.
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
        const string outputPath = "output_bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Initialize the bookmark editor (it does not implement IDisposable)
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF file
        bookmarkEditor.BindPdf(inputPath);

        // Create the parent bookmark for Chapter 3 on page 10
        Bookmark chapter3 = new Bookmark
        {
            Title = "Chapter 3",
            PageNumber = 10,
            Action = "GoTo" // required for a navigation bookmark
        };

        // Create child bookmarks for sections on pages 11 and 12
        Bookmark section31 = new Bookmark
        {
            Title = "Section 3.1",
            PageNumber = 11,
            Action = "GoTo"
        };

        Bookmark section32 = new Bookmark
        {
            Title = "Section 3.2",
            PageNumber = 12,
            Action = "GoTo"
        };

        // Attach child bookmarks to the parent using the ChildItems collection
        chapter3.ChildItems.Add(section31);
        chapter3.ChildItems.Add(section32);

        // Add the bookmark hierarchy to the PDF – CreateBookmarks accepts a single Bookmark
        bookmarkEditor.CreateBookmarks(chapter3);

        // Save the updated PDF with the new bookmark structure
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
