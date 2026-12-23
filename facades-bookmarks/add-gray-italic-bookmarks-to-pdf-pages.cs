// Add Gray Italic Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a gray italic bookmark for each page,
// and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using System.Drawing;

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

        // Obtain the number of pages using a Document (wrapped in using)
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // PdfBookmarkEditor does not implement IDisposable, so no using block
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the source PDF
        bookmarkEditor.BindPdf(inputPath);

        // Create a gray italic bookmark for each page
        for (int i = 1; i <= pageCount; i++)
        {
            // Build a Bookmark object (facade model)
            Bookmark bm = new Bookmark
            {
                Title = $"Page {i}",
                PageNumber = i,
                ItalicFlag = true,          // italic style
                TitleColor = System.Drawing.Color.Gray // gray color – System.Drawing.Color required
            };

            // Add the bookmark to the PDF via CreateBookmarks overload that accepts a Bookmark
            bookmarkEditor.CreateBookmarks(bm);
        }

        // Save the modified PDF
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
