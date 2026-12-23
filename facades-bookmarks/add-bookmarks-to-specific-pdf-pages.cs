// Add Bookmarks to Specific PDF Pages
//
// Demonstrates how to load a PDF with PdfBookmarkEditor, bind it, create bookmarks for pages 5‑7
// with custom titles, and save the updated document.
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

        // Verify the source PDF exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
        var editor = new PdfBookmarkEditor();

        // Bind the PDF to the editor.
        editor.BindPdf(inputPath);

        // Create bookmarks for pages 5, 6, and 7 with the required titles.
        editor.CreateBookmarkOfPage("Part 1", 5);
        editor.CreateBookmarkOfPage("Part 2", 6);
        editor.CreateBookmarkOfPage("Part 3", 7);

        // Save the PDF with the new bookmarks.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}