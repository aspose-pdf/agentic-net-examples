// Add Red Bold Bookmarks to All PDF Pages with a Child Bookmark
//
// Shows how to use PdfBookmarkEditor to create red bold bookmarks for every page of a PDF, add a
// child bookmark under page five, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing; // for System.Drawing.Color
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

        // Get the number of pages – PdfBookmarkEditor does not expose this, use PdfFileInfo
        int pageCount;
        using (var info = new PdfFileInfo(inputPath))
        {
            pageCount = info.NumberOfPages;
        }

        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the PDF to the editor
            editor.BindPdf(inputPath);

            // Remove any existing bookmarks first
            editor.DeleteBookmarks();

            // Build a list of top‑level bookmarks (one per page)
            List<Bookmark> topBookmarks = new List<Bookmark>();
            Bookmark pageFiveBookmark = null;

            for (int i = 1; i <= pageCount; i++)
            {
                var bm = new Bookmark
                {
                    Title = $"Page {i}",
                    PageNumber = i,
                    Level = 0,                     // root level
                    TitleColor = System.Drawing.Color.Red,
                    BoldFlag = true
                };
                topBookmarks.Add(bm);
                if (i == 5) pageFiveBookmark = bm; // keep reference to page‑5 bookmark
            }

            // Add a child bookmark under the page‑5 bookmark
            if (pageFiveBookmark != null)
            {
                var child = new Bookmark
                {
                    Title = "Subsection",
                    PageNumber = 5,
                    Level = 1,                     // one level deeper than its parent
                    TitleColor = System.Drawing.Color.Red,
                    BoldFlag = true
                };
                // Initialise the child collection if needed and add the child
                if (pageFiveBookmark.ChildItems == null)
                    pageFiveBookmark.ChildItems = new Bookmarks();
                pageFiveBookmark.ChildItems.Add(child);
            }

            // Create the bookmarks in the PDF (each top‑level bookmark may contain children)
            foreach (var bm in topBookmarks)
            {
                editor.CreateBookmarks(bm);
            }

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
