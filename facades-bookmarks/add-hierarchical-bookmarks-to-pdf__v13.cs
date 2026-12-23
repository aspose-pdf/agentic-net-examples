// Add Hierarchical Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a parent bookmark with child and
// sub‑child items, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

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

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF file.
        bookmarkEditor.BindPdf(inputPath);

        // Build the bookmark hierarchy using the Bookmark facade class.
        // Parent bookmark.
        Bookmark parent = new Bookmark
        {
            Title = "Parent Bookmark",
            PageNumber = 1,
            BoldFlag = true,
            Open = true,
            // Fully qualify System.Drawing.Color to avoid ambiguity with Aspose.Pdf.Color.
            TitleColor = System.Drawing.Color.Blue
        };

        // First child and its sub‑child.
        Bookmark child1 = new Bookmark
        {
            Title = "Child 1",
            PageNumber = 2,
            Open = false
        };
        Bookmark child1_1 = new Bookmark
        {
            Title = "Child 1.1",
            PageNumber = 3,
            Open = false
        };
        child1.ChildItems = new Bookmarks();
        child1.ChildItems.Add(child1_1);

        // Second child and its sub‑child.
        Bookmark child2 = new Bookmark
        {
            Title = "Child 2",
            PageNumber = 4,
            Open = false
        };
        Bookmark child2_1 = new Bookmark
        {
            Title = "Child 2.1",
            PageNumber = 5,
            Open = false
        };
        child2.ChildItems = new Bookmarks();
        child2.ChildItems.Add(child2_1);

        // Attach children to the parent.
        parent.ChildItems = new Bookmarks();
        parent.ChildItems.Add(child1);
        parent.ChildItems.Add(child2);

        // Create the bookmarks in the PDF.
        bookmarkEditor.CreateBookmarks(parent);

        // Save the PDF with the new bookmark hierarchy.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
