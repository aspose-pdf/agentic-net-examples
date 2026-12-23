// Rename PDF Bookmark and Export to XML
//
// Demonstrates how to bind a PDF with PdfBookmarkEditor, change a bookmark title, and export the
// updated bookmark tree to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string outputXmlPath  = "updated.xml";
        const string oldTitle       = "OldTitle";
        const string newTitle       = "NewTitle";

        // Verify input PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // PdfBookmarkEditor implements IDisposable – wrap in using for deterministic cleanup
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the PDF document to the editor
            bookmarkEditor.BindPdf(inputPdfPath);

            // Rename the bookmark title from OldTitle to NewTitle
            // The correct method is ModifyBookmarks(sourceTitle, destinationTitle)
            bookmarkEditor.ModifyBookmarks(oldTitle, newTitle);

            // Export the updated bookmark tree to an XML file
            // The method name is ExportBookmarksToXML (note the capital "XML")
            bookmarkEditor.ExportBookmarksToXML(outputXmlPath);
        }

        Console.WriteLine($"Bookmark title updated and exported to '{outputXmlPath}'.");
    }
}
