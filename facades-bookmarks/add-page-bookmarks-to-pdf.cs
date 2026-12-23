// Add Page Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF, creating a bookmark for each page, and saving the updated document
// using Aspose.Pdf.Facades.PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;               // for PdfFileInfo
using Aspose.Pdf.Facades;      // Bookmark resides here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor implements IDisposable – use a using block for deterministic cleanup
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Load the PDF to be edited
            editor.BindPdf(inputPath);

            // Get the number of pages – PdfBookmarkEditor does not expose GetPageCount.
            // Use PdfFileInfo (or Document.Pages.Count) instead.
            int pageCount;
            using (PdfFileInfo info = new PdfFileInfo(inputPath))
            {
                pageCount = info.NumberOfPages;
            }

            // Pages are 1‑based; create a bookmark for each page.
            for (int i = 1; i <= pageCount; i++)
            {
                // The facade Bookmark uses Title, PageNumber and Action (as strings).
                var bm = new Bookmark
                {
                    Title      = $"Page {i}",
                    PageNumber = i,
                    Action     = "GoTo"   // required for a navigation bookmark
                };

                // Add the bookmark to the document's outline. The method accepts a single Bookmark.
                editor.CreateBookmarks(bm);
            }

            // Save the PDF with the new bookmarks
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
