// Create Magenta Bold Italic Bookmarks for All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, generating a magenta colored bold‑italic
// bookmark for each page, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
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

        // Bind the PDF to the bookmark editor and create magenta, bold‑italic bookmarks for every page.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            editor.BindPdf(inputPath);

            // Create a bookmark for each page. The overload accepts a System.Drawing.Color and
            // flags for bold and italic styling.
            editor.CreateBookmarks(Color.Magenta, true, true);

            // Save the PDF with the new bookmarks.
            editor.Save(outputPath);
        }
    }
}
