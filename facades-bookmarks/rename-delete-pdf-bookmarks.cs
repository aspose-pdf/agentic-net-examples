// Rename and Delete PDF Bookmarks with PdfBookmarkEditor
//
// Shows how to bind a PDF, rename a bookmark, delete another bookmark, and save the updated
// document using Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does NOT implement IDisposable, so no using block.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the PDF document to the editor.
        bookmarkEditor.BindPdf(inputPath);

        // Rename bookmark "OldSection" to "NewSection" using ModifyBookmarks.
        // If the source bookmark does not exist, the method does nothing.
        bookmarkEditor.ModifyBookmarks("OldSection", "NewSection");

        // Delete bookmark "Obsolete" if it exists using the one‑argument overload of DeleteBookmarks.
        bookmarkEditor.DeleteBookmarks("Obsolete");

        // Save the modified PDF.
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmarks updated and saved to '{outputPath}'.");
    }
}
