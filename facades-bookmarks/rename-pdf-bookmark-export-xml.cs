// Rename PDF Bookmark and Export to XML
//
// Shows how to bind a PDF with PdfBookmarkEditor, rename a specific bookmark, and export the
// updated bookmarks to an XML file.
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
        const string outputXml = "renamed.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the PDF document
            editor.BindPdf(pdfPath);

            // Rename the bookmark "OldChapter" to "NewChapter"
            editor.ModifyBookmarks("OldChapter", "NewChapter");

            // Export the updated bookmarks to an XML file
            editor.ExportBookmarksToXML(outputXml);
        }

        Console.WriteLine($"Bookmarks updated and exported to '{outputXml}'.");
    }
}
