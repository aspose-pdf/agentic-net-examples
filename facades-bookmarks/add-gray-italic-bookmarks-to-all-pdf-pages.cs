// Add Gray Italic Bookmarks to All PDF Pages
//
// Demonstrates how to use PdfBookmarkEditor to bind a PDF, create a bookmark on each page with gray
// color and italic style, and save the updated document.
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

        // PdfBookmarkEditor does not implement IDisposable; no using block needed.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the source PDF.
        bookmarkEditor.BindPdf(inputPath);

        // Create a bookmark for every page using gray color and italic style.
        // Use fully qualified System.Drawing.Color to avoid ambiguity with Aspose.Pdf.Color.
        bookmarkEditor.CreateBookmarks(System.Drawing.Color.Gray, false, true);

        // Save the PDF with the new bookmarks.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
