// Add Cyan Bold Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF, binding it with PdfBookmarkEditor, creating a cyan‑colored bold
// bookmark for each page, and saving the updated document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine the number of pages in the source PDF
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count; // 1‑based page count
        }

        // Create the bookmark editor (it does not implement IDisposable)
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the source PDF to the editor
        bookmarkEditor.BindPdf(inputPath);

        // Add a cyan colored, bold bookmark for each page
        for (int i = 1; i <= pageCount; i++)
        {
            Bookmark bm = new Bookmark
            {
                Title = $"Page {i}",
                PageNumber = i,
                // Bookmark.TitleColor expects System.Drawing.Color, not Aspose.Pdf.Color
                TitleColor = System.Drawing.Color.Cyan,
                BoldFlag = true
            };
            // Create a single bookmark (CreateBookmarks takes a single Bookmark instance)
            bookmarkEditor.CreateBookmarks(bm);
        }

        // Save the PDF with the new bookmarks
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
