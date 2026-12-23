// Delete a PDF Bookmark and Export Remaining Bookmarks to XML
//
// Shows how to bind a PDF with PdfBookmarkEditor, delete the bookmark named "References", and
// export the remaining bookmarks to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputXml = "remaining.xml";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPdf}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so no using block is required
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the PDF document to the editor
        bookmarkEditor.BindPdf(inputPdf);

        // Delete the bookmark titled "References" (if it exists)
        // The overload with a string deletes by title; missing titles are ignored.
        bookmarkEditor.DeleteBookmarks("References");

        // Export the remaining bookmarks to an XML file
        // ExportBookmarksToXML is the correct instance method name.
        bookmarkEditor.ExportBookmarksToXML(outputXml);

        Console.WriteLine($"Bookmarks exported to '{outputXml}'.");
    }
}
