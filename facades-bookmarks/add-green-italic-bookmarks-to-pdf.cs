// Add Page Bookmarks with Green Italic Style to PDF
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bookmark for each page using a
// green color and italic style, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for Color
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

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the source PDF
            bookmarkEditor.BindPdf(inputPath);

            // Create a bookmark for each page with green color and italic style
            // CreateBookmarks(Color, bool boldFlag, bool italicFlag) creates page‑wise bookmarks.
            bookmarkEditor.CreateBookmarks(Color.Green, false, true);

            // Save the PDF with the new bookmarks
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
