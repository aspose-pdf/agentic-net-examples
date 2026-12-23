// Add Bookmarks to PDF Pages using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating bookmarks for specific pages, and
// saving the updated document.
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
        const string outputPath = "output_bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use a using block to ensure resources are released
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Load the PDF document
            bookmarkEditor.BindPdf(inputPath);

            // Create bookmarks for pages 6, 7, and 8
            bookmarkEditor.CreateBookmarkOfPage("Section X", 6);
            bookmarkEditor.CreateBookmarkOfPage("Section Y", 7);
            bookmarkEditor.CreateBookmarkOfPage("Section Z", 8);

            // Save the PDF with the new bookmarks
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
