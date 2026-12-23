// Add Red Bookmarks to All PDF Pages
//
// Shows how to use PdfBookmarkEditor to create regular red-colored bookmarks for every page of an
// existing PDF and save the updated document.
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

        // Determine the number of pages in the PDF
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count; // 1‑based indexing
        }

        // Create a PdfBookmarkEditor to manipulate bookmarks
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF file
            bookmarkEditor.BindPdf(inputPath);

            // Add a regular (non‑bold, non‑italic) red bookmark for each page
            for (int i = 1; i <= pageCount; i++)
            {
                Bookmark bm = new Bookmark();
                bm.Title = $"Page {i}";
                bm.PageNumber = i;
                // TitleColor expects System.Drawing.Color, not Aspose.Pdf.Color
                bm.TitleColor = System.Drawing.Color.Red;
                bm.BoldFlag = false;
                bm.ItalicFlag = false;
                // Create the bookmark in the PDF
                bookmarkEditor.CreateBookmarks(bm);
            }

            // Save the PDF with the new bookmarks
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
