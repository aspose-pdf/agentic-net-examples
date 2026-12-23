// Add Purple Bold Italic Bookmarks to Each PDF Page
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bookmark for every page with purple
// color, bold and italic styling, and saving the updated document.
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
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine the number of pages in the source PDF
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Bind the PDF to the bookmark editor and create bookmarks for each page
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPath);

            for (int i = 1; i <= pageCount; i++)
            {
                Bookmark bm = new Bookmark
                {
                    Title      = $"Page {i}",
                    PageNumber = i,
                    // Bookmark.TitleColor expects System.Drawing.Color
                    TitleColor = System.Drawing.Color.Purple,
                    BoldFlag   = true,
                    ItalicFlag = true
                };

                // Add the single bookmark to the document
                bookmarkEditor.CreateBookmarks(bm);
            }

            // Save the PDF with the new bookmarks
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
