// Create Italic Bookmarks for All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, generating a bookmark for each page using
// italic style, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF to the bookmark editor (PdfBookmarkEditor is not disposable)
        var bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Create an italic bookmark for each page. The overload that accepts a
        // System.Drawing.Color and two Boolean flags creates a bookmark for every
        // page using the supplied style. Here we keep the default black color,
        // disable bold and enable italic.
        bookmarkEditor.CreateBookmarks(System.Drawing.Color.Black, boldFlag: false, italicFlag: true);

        // Save the updated PDF with the new bookmarks
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}