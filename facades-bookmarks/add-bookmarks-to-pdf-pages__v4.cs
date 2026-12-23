// Add Bookmarks to Specific PDF Pages
//
// Demonstrates how to use PdfBookmarkEditor to bind a PDF, create page bookmarks for pages 7‑9 with
// custom titles, and save the updated document.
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
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
        var editor = new PdfBookmarkEditor();
        editor.BindPdf(inputPath);

        // Create bookmarks for pages 7, 8, and 9 using the correct API.
        editor.CreateBookmarkOfPage("Block X", 7);
        editor.CreateBookmarkOfPage("Block Y", 8);
        editor.CreateBookmarkOfPage("Block Z", 9);

        // Save the PDF with the new bookmarks and close the editor.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
