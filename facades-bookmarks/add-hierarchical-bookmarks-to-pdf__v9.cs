// Add Hierarchical Bookmarks to PDF with PdfBookmarkEditor
//
// Shows how to load a PDF, create a parent bookmark with a child bookmark, and save the document
// using Aspose.Pdf.Facades.PdfBookmarkEditor.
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

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Load the PDF document to edit its bookmarks
            bookmarkEditor.BindPdf(inputPath);

            // Create the parent bookmark "Section 1" pointing to page 2
            Bookmark parent = new Bookmark();
            parent.Title      = "Section 1";
            parent.PageNumber = 2;          // page numbers are 1‑based
            parent.Level      = 1;          // top‑level (optional – hierarchy defines it)

            // Create the child bookmark "Subsection 1.1" pointing to page 3
            Bookmark child = new Bookmark();
            child.Title      = "Subsection 1.1";
            child.PageNumber = 3;
            child.Level      = 2;          // child level (optional)

            // Attach the child to the parent
            parent.ChildItems.Add(child);

            // Add the bookmark hierarchy to the PDF
            bookmarkEditor.CreateBookmarks(parent);

            // Save the PDF with the new bookmark structure
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
