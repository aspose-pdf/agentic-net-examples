// Add Bookmark to PDF Page Using PdfBookmarkEditor
//
// Demonstrates how to load a PDF, bind it with PdfBookmarkEditor, create a bookmark titled "Editor
// Note" on page nine, and save the updated document.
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
        const string outputPath = "output.pdf";
        const string bookmarkTitle = "Editor Note";
        const int pageNumber = 9; // page numbers are 1‑based

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use PdfBookmarkEditor (the Facades class that manages bookmarks)
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            editor.BindPdf(inputPath);                       // bind the source PDF
            editor.CreateBookmarkOfPage(bookmarkTitle, pageNumber); // add bookmark on page 9
            editor.Save(outputPath);                         // persist changes
        }

        Console.WriteLine($"Bookmark '{bookmarkTitle}' added on page {pageNumber} and saved to '{outputPath}'.");
    }
}
