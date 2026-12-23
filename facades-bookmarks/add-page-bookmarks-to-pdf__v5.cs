// Add Page Bookmarks to PDF with PdfBookmarkEditor
//
// Shows how to load a PDF, create a bookmark for each page without any visual style, and save the
// updated document using Aspose.Pdf.Facades.PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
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

        // Obtain the number of pages via PdfFileInfo (PdfBookmarkEditor has no GetPageCount).
        var fileInfo = new PdfFileInfo(inputPath);
        int pageCount = fileInfo.NumberOfPages;
        fileInfo.Close();

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the source PDF file.
            bookmarkEditor.BindPdf(inputPath);

            // Create a bookmark for each page using CreateBookmarkOfPage.
            for (int pageNumber = 1; pageNumber <= pageCount; pageNumber++)
            {
                string title = $"Page {pageNumber}";
                bookmarkEditor.CreateBookmarkOfPage(title, pageNumber);
            }

            // Save the PDF with the new bookmarks.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
