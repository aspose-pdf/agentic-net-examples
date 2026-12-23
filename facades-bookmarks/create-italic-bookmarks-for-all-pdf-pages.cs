// Add Italic Bookmarks to All PDF Pages
//
// Demonstrates how to use PdfBookmarkEditor to create italic‑styled bookmarks for each page of a
// PDF and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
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

        int pageCount;
        // Obtain the number of pages using Document (wrapped in using)
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Use PdfBookmarkEditor to add italic bookmarks for each page
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the PDF file (can also bind a Document instance)
            bookmarkEditor.BindPdf(inputPath);

            for (int i = 1; i <= pageCount; i++)
            {
                // Create a Bookmark object, set its properties and the Italic flag
                Bookmark bm = new Bookmark();
                bm.Title = $"Page {i}";
                bm.PageNumber = i;
                bm.ItalicFlag = true;               // make the title italic
                bm.BoldFlag = false;                // optional – ensure not bold
                bm.Open = true;                     // optional – expanded in the outline pane
                // Add the bookmark to the PDF via CreateBookmarks overload that accepts a single Bookmark
                bookmarkEditor.CreateBookmarks(bm);
            }

            // Save the modified PDF
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
