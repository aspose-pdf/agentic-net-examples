// Add Bookmarks to Specific PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating bookmarks for pages 3‑5, and saving
// the updated document.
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

        // PdfBookmarkEditor does not implement IDisposable; no using block needed.
        var editor = new PdfBookmarkEditor();
        editor.BindPdf(inputPath);

        // Create bookmarks for pages 3, 4, and 5 using the correct API.
        editor.CreateBookmarkOfPage("Part A", 3);
        editor.CreateBookmarkOfPage("Part B", 4);
        editor.CreateBookmarkOfPage("Part C", 5);

        // Save the PDF with the new bookmarks and close the editor.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
