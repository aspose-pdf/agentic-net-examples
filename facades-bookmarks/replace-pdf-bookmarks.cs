// Refresh PDF Bookmarks from XML using PdfBookmarkEditor
//
// Shows how to bind a PDF, delete all existing bookmarks, import new bookmarks from an XML file,
// and save the updated PDF with Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string bookmarksXml = "fresh.xml";

        // Verify that the required files exist.
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bookmarksXml))
        {
            Console.Error.WriteLine($"Bookmarks XML not found: {bookmarksXml}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so a plain instance is sufficient.
        var bookmarkEditor = new PdfBookmarkEditor();

        // Bind the source PDF file to the editor.
        bookmarkEditor.BindPdf(inputPdf);

        // Delete any existing bookmarks in the PDF.
        // The correct method name is DeleteBookmarks (no arguments) – it removes all bookmarks.
        bookmarkEditor.DeleteBookmarks();

        // Import fresh bookmarks from the provided XML file.
        // The facade provides ImportBookmarksWithXML for XML import.
        bookmarkEditor.ImportBookmarksWithXML(bookmarksXml);

        // Save the updated PDF with the new bookmark structure.
        bookmarkEditor.Save(outputPdf);

        Console.WriteLine($"Bookmarks have been refreshed and saved to '{outputPdf}'.");
    }
}
