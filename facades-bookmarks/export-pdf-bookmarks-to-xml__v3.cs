// Export PDF Bookmarks to XML using PdfBookmarkEditor
//
// Demonstrates how to bind a PDF document with PdfBookmarkEditor, export all its bookmarks to an
// XML file, and clean up resources using a using block.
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
        const string xmlPath = "bookmarks_list.xml";

        // Verify the source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // PdfBookmarkEditor implements IDisposable – wrap it in a using block
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the PDF document to the editor
            bookmarkEditor.BindPdf(pdfPath);

            // Export all existing bookmarks to an XML file (correct method name)
            bookmarkEditor.ExportBookmarksToXML(xmlPath);

            // Close is optional; the using statement will dispose the editor
            // bookmarkEditor.Close();
        }

        Console.WriteLine($"Bookmarks exported to '{xmlPath}'.");
    }
}
