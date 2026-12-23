// Add Bookmarks to Specific PDF Pages
//
// Demonstrates how to load an existing PDF with PdfBookmarkEditor, create bookmarks for pages
// 10‑12, and save the updated document.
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

        // Initialize the bookmark editor inside a using block to ensure resources are released
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF document
            bookmarkEditor.BindPdf(inputPath);

            // Create bookmarks for pages 10, 11, and 12 using the correct API method
            bookmarkEditor.CreateBookmarkOfPage("Topic X", 10);
            bookmarkEditor.CreateBookmarkOfPage("Topic Y", 11);
            bookmarkEditor.CreateBookmarkOfPage("Topic Z", 12);

            // Save the PDF with the new bookmarks
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
