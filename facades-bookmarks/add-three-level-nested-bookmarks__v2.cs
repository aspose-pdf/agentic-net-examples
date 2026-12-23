// Create Three-Level Nested Bookmarks with PdfBookmarkEditor
//
// Demonstrates loading a PDF, building a three-level bookmark hierarchy (Series A → Episode 1 →
// Scene 1.1) using PdfBookmarkEditor, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // Bookmark class lives in this namespace

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use PdfBookmarkEditor to create a three‑level nested bookmark hierarchy
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Load the PDF document
            editor.BindPdf(inputPath);

            // ----- Build the bookmark objects -----
            // Top‑level bookmark (Series A)
            Bookmark parent = new Bookmark
            {
                Title = "Series A",
                PageNumber = 1,
                Action = "GoTo",
                Level = 1,
                Open = true,
                ChildItems = new Bookmarks()
            };

            // Child bookmark (Episode 1)
            Bookmark child = new Bookmark
            {
                Title = "Episode 1",
                PageNumber = 2,
                Action = "GoTo",
                Level = 2,
                Open = true,
                ChildItems = new Bookmarks()
            };

            // Sub‑child bookmark (Scene 1.1)
            Bookmark subChild = new Bookmark
            {
                Title = "Scene 1.1",
                PageNumber = 3,
                Action = "GoTo",
                Level = 3,
                Open = true
            };

            // Assemble the hierarchy
            child.ChildItems.Add(subChild);
            parent.ChildItems.Add(child);

            // Add the hierarchy to the PDF
            editor.CreateBookmarks(parent);

            // Save the updated PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
