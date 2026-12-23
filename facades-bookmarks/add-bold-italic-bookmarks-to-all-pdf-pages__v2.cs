// Add Bold and Italic Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bold and italic bookmark for each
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
        const string inputPath  = "input.pdf";
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Determine the number of pages in the source PDF
            int pageCount;
            using (Document doc = new Document(inputPath))
            {
                pageCount = doc.Pages.Count;
            }

            // Initialise the bookmark editor and bind the PDF
            PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();
            bookmarkEditor.BindPdf(inputPath);

            // Create a bookmark for each page – bold and italic styling
            for (int i = 1; i <= pageCount; i++)
            {
                Bookmark bm = new Bookmark
                {
                    Title      = $"Page {i}",
                    PageNumber = i,
                    Action     = "GoTo",   // string action as required by the API
                    BoldFlag   = true,
                    ItalicFlag = true
                };

                // Add the bookmark to the document (root level) via CreateBookmarks overload
                bookmarkEditor.CreateBookmarks(bm);
            }

            // Save the PDF with the newly added bookmarks
            bookmarkEditor.Save(outputPath);

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
