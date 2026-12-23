// Add Hierarchical Bookmarks to PDF
//
// Shows how to load a PDF, create a top‑level bookmark with a child bookmark, and save the updated
// document using Aspose.Pdf.Facades.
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

        // Use PdfBookmarkEditor to manipulate bookmarks (PdfContentEditor has no AddBookmark).
        using (var bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPath);

            // Create the top‑level bookmark "Chapter 10" on page 11.
            var chapter = new Bookmark
            {
                Title = "Chapter 10",
                PageNumber = 11,
                Level = 1
            };

            // Create the child bookmark "Section 10.1" on page 12.
            var section = new Bookmark
            {
                Title = "Section 10.1",
                PageNumber = 12,
                Level = 2
            };

            // Build the hierarchy.
            chapter.ChildItems.Add(section);

            // Add the bookmark tree to the PDF.
            bookmarkEditor.CreateBookmarks(chapter);

            // Save the updated PDF.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
