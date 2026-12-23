// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bookmark titled "Conclusion" on
// page 15, and saving the updated file.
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
        const string outputPath = "output_with_bookmark.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so a using block is not required.
        PdfBookmarkEditor editor = new PdfBookmarkEditor();

        // Load the PDF document.
        editor.BindPdf(inputPath);

        // Create a bookmark titled "Conclusion" that points to page 15 (pages are 1‑based).
        editor.CreateBookmarkOfPage("Conclusion", 15);

        // Save the updated PDF.
        editor.Save(outputPath);

        // Release any internal resources.
        editor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
