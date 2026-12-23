// Add Bold Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bold bookmark for each page, and
// saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;               // Bookmark class
using System.Drawing;          // Color (if needed)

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

        // ---------------------------------------------------------------------
        // 1. Bind the PDF with PdfBookmarkEditor (no IDisposable in older versions)
        // ---------------------------------------------------------------------
        PdfBookmarkEditor editor = new PdfBookmarkEditor();
        editor.BindPdf(inputPath);

        // ---------------------------------------------------------------------
        // 2. Determine the number of pages. PdfBookmarkEditor does not expose a
        //    GetPageCount method, so we use PdfFileInfo which is part of the
        //    Facades namespace.
        // ---------------------------------------------------------------------
        int pageCount;
        using (PdfFileInfo info = new PdfFileInfo(inputPath))
        {
            pageCount = info.NumberOfPages;
        }

        // ---------------------------------------------------------------------
        // 3. Create a bold bookmark for each page. The correct way is to build a
        //    Bookmark object, set its properties (Title, PageNumber, BoldFlag),
        //    and add it via CreateBookmarks(Bookmark).
        // ---------------------------------------------------------------------
        for (int i = 1; i <= pageCount; i++)
        {
            Bookmark bm = new Bookmark
            {
                Title = $"Page {i}",
                PageNumber = i,
                BoldFlag = true   // make the bookmark bold
                // ItalicFlag defaults to false; other properties can stay default
            };

            // Add the bookmark to the document
            editor.CreateBookmarks(bm);
        }

        // ---------------------------------------------------------------------
        // 4. Save the modified PDF and release resources.
        // ---------------------------------------------------------------------
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
