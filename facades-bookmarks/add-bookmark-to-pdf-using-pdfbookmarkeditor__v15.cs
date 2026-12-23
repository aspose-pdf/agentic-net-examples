// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates how to load an existing PDF, create a top‑level bookmark titled "Foreword" on page
// 2, and save the updated document using Aspose.Pdf.Facades.PdfBookmarkEditor.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
        var bookmarkEditor = new PdfBookmarkEditor();

        // Load (bind) the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Add a top‑level bookmark titled "Foreword" that points to page 2.
        // The correct method on PdfBookmarkEditor is CreateBookmarkOfPage.
        bookmarkEditor.CreateBookmarkOfPage("Foreword", 2);

        // Save the PDF with the new bookmark.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
