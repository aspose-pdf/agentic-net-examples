// Delete a PDF Bookmark and Export Remaining Bookmarks to XML
//
// Shows how to bind a PDF with PdfBookmarkEditor, remove a bookmark named "Glossary", and export
// the remaining bookmarks to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputXml = "after_delete.xml";

        // Verify the source PDF exists.
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, instantiate directly.
        var bookmarkEditor = new PdfBookmarkEditor();

        // Bind the PDF document to the editor.
        bookmarkEditor.BindPdf(pdfPath);

        // Delete the bookmark titled "Glossary". The method returns void, not a bool.
        bookmarkEditor.DeleteBookmarks("Glossary");
        Console.WriteLine("Attempted to delete bookmark 'Glossary'.");

        // Export the remaining bookmarks to an XML file.
        bookmarkEditor.ExportBookmarksToXML(outputXml);
        Console.WriteLine($"Remaining bookmarks exported to '{outputXml}'.");
    }
}
