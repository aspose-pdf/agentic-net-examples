// Add Black Bookmarks to Each PDF Page
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a regular black-colored bookmark for
// every page, and saving the updated document.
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
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Get the number of pages in the source PDF
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count; // 1‑based indexing
        }

        // PdfBookmarkEditor does not implement IDisposable
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Create a regular (non‑bold, non‑italic) black bookmark for each page
        for (int i = 1; i <= pageCount; i++)
        {
            Bookmark bm = new Bookmark
            {
                Title = $"Page {i}",
                PageNumber = i,
                TitleColor = System.Drawing.Color.Black // System.Drawing.Color is required
                // BoldFlag and ItalicFlag are false by default
            };
            // Add the bookmark to the document
            bookmarkEditor.CreateBookmarks(bm);
        }

        // Save the PDF with the new bookmarks
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
