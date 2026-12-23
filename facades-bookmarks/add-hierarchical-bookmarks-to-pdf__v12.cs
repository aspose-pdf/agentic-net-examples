// Add Hierarchical Bookmarks to PDF with PdfBookmarkEditor
//
// Demonstrates loading a PDF, creating a parent bookmark with three child bookmarks, and saving the
// updated document using Aspose.Pdf.Facades.PdfBookmarkEditor.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create the bookmark editor (does not implement IDisposable)
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Load the PDF document
        bookmarkEditor.BindPdf(inputPath);

        // Build the bookmark hierarchy using the Bookmark facade class
        Bookmark parent = new Bookmark();
        parent.Title = "Main Topics";
        parent.PageNumber = 1;          // page where the parent points
        parent.Level = 0;               // top‑level bookmark
        parent.Open = true;             // expanded by default (optional)

        Bookmark child1 = new Bookmark();
        child1.Title = "Topic 1";
        child1.PageNumber = 2;
        child1.Level = 1;               // one level deeper than parent

        Bookmark child2 = new Bookmark();
        child2.Title = "Topic 2";
        child2.PageNumber = 3;
        child2.Level = 1;

        Bookmark child3 = new Bookmark();
        child3.Title = "Topic 3";
        child3.PageNumber = 4;
        child3.Level = 1;

        // Attach children to the parent
        parent.ChildItems.Add(child1);
        parent.ChildItems.Add(child2);
        parent.ChildItems.Add(child3);

        // Create the bookmarks in the PDF (single Bookmark instance, not a collection)
        bookmarkEditor.CreateBookmarks(parent);

        // Save the updated PDF
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
