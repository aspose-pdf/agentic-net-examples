// Add Red Bold Italic Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a red, bold‑italic bookmark for each
// page, and saving the updated document.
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

        // Determine the number of pages in the source PDF.
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we manage it manually.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Create a red, bold‑italic bookmark for each page.
        for (int i = 1; i <= pageCount; i++)
        {
            Bookmark bm = new Bookmark();
            bm.Title = $"Page {i}";
            bm.PageNumber = i;
            // TitleColor expects System.Drawing.Color, not Aspose.Pdf.Color.
            bm.TitleColor = System.Drawing.Color.Red; // red colour, bold & italic
            bm.BoldFlag = true;          // bold
            bm.ItalicFlag = true;        // italic
            // Add the bookmark to the document via the editor.
            bookmarkEditor.CreateBookmarks(bm);
        }

        // Save the PDF with the newly added bookmarks.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
