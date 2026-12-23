// Add Bookmark to Last Page of PDF
//
// Demonstrates how to load a PDF, determine its last page, and add a "References" bookmark pointing
// to that page using Aspose.Pdf's PdfBookmarkEditor.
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

        // Determine the last page number (Aspose.Pdf uses 1‑based indexing)
        int lastPageNumber;
        using (var doc = new Document(inputPath))
        {
            lastPageNumber = doc.Pages.Count;
        }

        // Bind the PDF to the bookmark editor (PdfBookmarkEditor does NOT implement IDisposable)
        var editor = new PdfBookmarkEditor();
        editor.BindPdf(inputPath);

        // Create a single bookmark that points to the last page
        var bookmark = new Bookmark
        {
            Title = "References",
            PageNumber = lastPageNumber,
            Action = "GoTo" // required action string for a page‑go‑to bookmark
        };

        // Add the bookmark – use CreateBookmarks(Bookmark) (there is no AddBookmark method)
        editor.CreateBookmarks(bookmark);

        // Save the modified PDF and close the editor
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
