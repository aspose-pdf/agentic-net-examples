// Add Navy Italic Bookmarks to All PDF Pages
//
// Demonstrates how to use PdfBookmarkEditor to add navy‑colored italic bookmarks for each page of a
// PDF and save the updated document.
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

        // Determine the number of pages in the PDF
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Bind the PDF to the bookmark editor (PdfBookmarkEditor does not implement IDisposable)
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Create a navy‑colored italic bookmark for each page
        for (int i = 1; i <= pageCount; i++)
        {
            Bookmark bm = new Bookmark
            {
                Title = $"Page {i}",
                PageNumber = i,
                TitleColor = System.Drawing.Color.Navy, // System.Drawing.Color is required
                ItalicFlag = true
            };
            bookmarkEditor.CreateBookmarks(bm); // add the bookmark to the document
        }

        // Save the PDF with the new bookmarks and close the editor
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
