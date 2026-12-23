// Add Bookmark to Last Page of PDF
//
// Shows how to load a PDF with PdfBookmarkEditor, create a bookmark titled "Index" that points to
// the document's last page, and save the updated file.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine the total number of pages (1‑based indexing)
        int lastPageNumber;
        using (var doc = new Document(inputPath))
        {
            lastPageNumber = doc.Pages.Count;
        }

        // Bind the PDF, add the bookmark on the last page, and save
        using (var bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPath); // Load the PDF

            // Create a single bookmark that points to the last page
            var bookmark = new Bookmark
            {
                Title = "Index",
                PageNumber = lastPageNumber,
                Action = "GoTo" // required action string for a page link
            };

            // Add the bookmark to the document
            bookmarkEditor.CreateBookmarks(bookmark);

            // Persist changes
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
