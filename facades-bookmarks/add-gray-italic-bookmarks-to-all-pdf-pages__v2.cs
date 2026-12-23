// Create Gray Italic Bookmarks for All PDF Pages
//
// Demonstrates how to load a PDF with PdfBookmarkEditor, generate gray-colored italic bookmarks for
// every page, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.Drawing; // for Color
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

        // Bind the PDF and create gray italic bookmarks for every page.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPath);

            // Create bookmarks for all pages with gray color, non‑bold, italic.
            // Overload: CreateBookmarks(System.Drawing.Color color, bool boldFlag, bool italicFlag)
            bookmarkEditor.CreateBookmarks(Color.Gray, false, true);

            // Save the updated PDF.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
