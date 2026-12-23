// Add Purple Bold Italic Bookmarks to All PDF Pages
//
// Shows how to load a PDF with PdfBookmarkEditor, create a bold, italic, purple bookmark for each
// page, and save the updated document.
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

        // Create the bookmark editor and bind the PDF
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPath);

            // Load the document to get the page count
            using (Document doc = new Document(inputPath))
            {
                int pageCount = doc.Pages.Count;

                // Add a bookmark for each page with bold, italic, purple style
                for (int i = 1; i <= pageCount; i++)
                {
                    Bookmark bm = new Bookmark
                    {
                        Title      = $"Page {i}",
                        PageNumber = i,
                        BoldFlag   = true,
                        ItalicFlag = true,
                        // Bookmark.TitleColor expects System.Drawing.Color
                        TitleColor = System.Drawing.Color.FromArgb(128, 0, 128) // purple
                    };

                    // Create the bookmark in the PDF
                    bookmarkEditor.CreateBookmarks(bm);
                }
            }

            // Save the PDF with the new bookmarks
            bookmarkEditor.Save(outputPath);
            bookmarkEditor.Close();
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
