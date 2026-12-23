// Add Page Bookmarks to PDF Using PdfBookmarkEditor
//
// Shows how to load a PDF with PdfBookmarkEditor, create a simple bookmark for each page without
// any visual style, and save the updated PDF.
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
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
        var editor = new PdfBookmarkEditor();

        // Bind the existing PDF file.
        editor.BindPdf(inputPath);

        // Retrieve the number of pages via the underlying Document object.
        int pageCount = editor.Document.Pages.Count; // pages are 1‑based

        // Create a simple bookmark for each page with no visual style.
        for (int i = 1; i <= pageCount; i++)
        {
            // CreateBookmarkOfPage adds the bookmark directly; no style parameters are needed.
            editor.CreateBookmarkOfPage($"Page {i}", i);
        }

        // Save the PDF with the new bookmarks.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
