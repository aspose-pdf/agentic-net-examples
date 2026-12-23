// Add Yellow Bold Italic Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a yellow-colored bold and italic
// bookmark for each page, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // Needed for System.Drawing.Color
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

        // Use PdfBookmarkEditor to add bookmarks
        using (var bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF
            bookmarkEditor.BindPdf(inputPath);

            // Get page count via PdfFileInfo (PdfBookmarkEditor has no GetPageCount)
            int pageCount = new PdfFileInfo(inputPath).NumberOfPages;

            // Create a bookmark for each page with yellow color, bold and italic style
            for (int i = 1; i <= pageCount; i++)
            {
                var bm = new Bookmark
                {
                    Title = $"Page {i}",
                    PageNumber = i,
                    Level = 1,
                    // Bookmark.TitleColor expects System.Drawing.Color, not Aspose.Pdf.Color
                    TitleColor = System.Drawing.Color.Yellow,
                    BoldFlag = true,
                    ItalicFlag = true
                };

                // Add the bookmark – the correct method is CreateBookmarks(Bookmark)
                bookmarkEditor.CreateBookmarks(bm);
            }

            // Save the modified PDF
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
