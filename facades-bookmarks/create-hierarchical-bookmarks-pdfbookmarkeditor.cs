// Add Hierarchical Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF, creating a parent bookmark with two child bookmarks each containing a
// sub‑child, and saving the updated PDF using Aspose.Pdf's PdfBookmarkEditor.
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

        // PdfBookmarkEditor does NOT implement IDisposable, so no using block.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();
        // Bind the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Build the bookmark hierarchy using the facade Bookmark model.
        Bookmark parent = new Bookmark();
        parent.Title = "Parent Bookmark";

        // First child and its grand‑child.
        Bookmark child1 = new Bookmark();
        child1.Title = "Child 1";
        Bookmark child1_1 = new Bookmark();
        child1_1.Title = "Child 1.1";
        child1.ChildItems.Add(child1_1);   // attach grand‑child to child1
        parent.ChildItems.Add(child1);     // attach child1 to parent

        // Second child and its grand‑child.
        Bookmark child2 = new Bookmark();
        child2.Title = "Child 2";
        Bookmark child2_1 = new Bookmark();
        child2_1.Title = "Child 2.1";
        child2.ChildItems.Add(child2_1);   // attach grand‑child to child2
        parent.ChildItems.Add(child2);     // attach child2 to parent

        // Add the constructed bookmark hierarchy to the PDF.
        bookmarkEditor.CreateBookmarks(parent);

        // Save the modified PDF.
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
