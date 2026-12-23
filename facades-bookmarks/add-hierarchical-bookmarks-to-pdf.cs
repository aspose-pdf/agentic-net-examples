// Add Hierarchical Bookmarks to PDF with PdfBookmarkEditor
//
// Shows how to load a PDF, create a parent bookmark with a child bookmark on specific pages, and
// save the updated file using Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using System.Drawing; // optional, for TitleColor if needed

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

        // PdfBookmarkEditor handles bookmark manipulation
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Load the PDF to be edited
            editor.BindPdf(inputPath);

            // Create parent bookmark on page 5
            Bookmark parent = new Bookmark
            {
                Title = "Chapter 2",
                PageNumber = 5,
                Action = "GoTo" // required for a navigation bookmark
            };

            // Create child bookmark on page 6
            Bookmark child = new Bookmark
            {
                Title = "Section 2.1",
                PageNumber = 6,
                Action = "GoTo"
            };

            // Build the hierarchy – use ChildItems collection
            parent.ChildItems.Add(child);

            // Add the parent (with its child) to the PDF – use CreateBookmarks(Bookmark)
            editor.CreateBookmarks(parent);

            // Save the updated PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
