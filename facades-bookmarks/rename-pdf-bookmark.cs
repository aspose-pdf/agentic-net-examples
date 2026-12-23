// Rename PDF Bookmark Using PdfBookmarkEditor
//
// Shows how to bind a PDF file, rename an existing bookmark from "Chapter1" to "Introduction", and
// save the modified document using Aspose.Pdf.Facades.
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

        // Create the bookmark editor (Facades API does NOT implement IDisposable)
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF file
        bookmarkEditor.BindPdf(inputPath);

        // Rename the bookmark titled "Chapter1" to "Introduction"
        // PdfBookmarkEditor provides a Rename‑like operation via ModifyBookmarks(sourceTitle, destinationTitle)
        bookmarkEditor.ModifyBookmarks("Chapter1", "Introduction");

        // Save the modified PDF
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmark updated and saved to '{outputPath}'.");
    }
}
