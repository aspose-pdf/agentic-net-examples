// Add Multiple Bookmarks to PDF using PdfBookmarkEditor
//
// Shows how to bind an existing PDF, create several bookmarks with different settings (open, zoom,
// bold/italic) and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.Drawing;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Facades; // Bookmark class lives here

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "multiBookmark.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Use PdfBookmarkEditor – it provides the bookmark‑related API.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF.
            editor.BindPdf(sourcePath);

            // 1. Simple bookmark – Chapter 1 on page 1.
            Bookmark bm1 = new Bookmark
            {
                Title = "Chapter 1",
                PageNumber = 1
            };
            editor.CreateBookmarks(bm1);

            // 2. Bookmark that is opened (expanded) by default – Chapter 2 on page 5.
            Bookmark bm2 = new Bookmark
            {
                Title = "Chapter 2",
                PageNumber = 5,
                Open = true // expands the node when the PDF is opened
            };
            editor.CreateBookmarks(bm2);

            // 3. Bookmark with a specific zoom (100%). – Appendix on page 10.
            Bookmark bm3 = new Bookmark
            {
                Title = "Appendix",
                PageNumber = 10,
                PageDisplay = "XYZ",          // enables explicit view parameters
                PageDisplay_Zoom = 100          // 100 % zoom
            };
            editor.CreateBookmarks(bm3);

            // 4. Bold and italic bookmark – References on page 12.
            Bookmark bm4 = new Bookmark
            {
                Title = "References",
                PageNumber = 12,
                BoldFlag = true,
                ItalicFlag = true
            };
            editor.CreateBookmarks(bm4);

            // Save the PDF with the new bookmarks.
            editor.Save(outputPath);
            editor.Close();
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
