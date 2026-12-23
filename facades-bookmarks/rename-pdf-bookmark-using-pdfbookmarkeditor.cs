// Rename PDF Bookmark Using PdfBookmarkEditor
//
// Demonstrates binding a PDF with PdfBookmarkEditor, renaming a specific bookmark, and saving the
// updated document.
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

        try
        {
            // PdfBookmarkEditor implements IDisposable, so wrap it in a using block
            using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
            {
                // Bind the PDF document to the editor
                bookmarkEditor.BindPdf(inputPath);

                // Rename the bookmark titled "Section2" to "Overview"
                // The correct method for renaming is ModifyBookmarks(sourceTitle, destinationTitle)
                bookmarkEditor.ModifyBookmarks("Section2", "Overview");

                // Save the updated PDF
                bookmarkEditor.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
