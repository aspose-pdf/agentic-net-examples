// Import and Export PDF Bookmarks Using PdfBookmarkEditor
//
// Shows how to bind a PDF with PdfBookmarkEditor, import bookmarks from an external XML file, and
// export the combined bookmark list to another XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string importXml = "extra.xml";
        const string exportXml = "full_export.xml";

        // Verify required files exist.
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(importXml))
        {
            Console.Error.WriteLine($"Import XML not found: {importXml}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the PDF document to the editor.
        bookmarkEditor.BindPdf(pdfPath);

        // Import bookmarks from the external XML file.
        // Correct method name is ImportBookmarksWithXML.
        bookmarkEditor.ImportBookmarksWithXML(importXml);

        // Export the complete bookmark list (including the imported ones) to XML.
        // Correct method name is ExportBookmarksToXML.
        bookmarkEditor.ExportBookmarksToXML(exportXml);

        Console.WriteLine($"Bookmarks imported from '{importXml}' and exported to '{exportXml}'.");
    }
}
