// Import and Export PDF Bookmarks Using PdfBookmarkEditor
//
// Demonstrates how to bind a PDF file, import bookmarks from an XML file, and export the combined
// bookmark list to a new XML file using Aspose.Pdf's PdfBookmarkEditor.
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
        const string importXml = "new_bookmarks.xml";
        const string exportXml = "combined.xml";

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

        // PdfBookmarkEditor implements IDisposable, so use a using block.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the PDF document to the editor.
            bookmarkEditor.BindPdf(pdfPath);

            // Import bookmarks from the external XML file.
            // Correct method name is ImportBookmarksWithXML.
            bookmarkEditor.ImportBookmarksWithXML(importXml);

            // Export the combined bookmark list (original + imported) to a new XML file.
            // Correct method name is ExportBookmarksToXML.
            bookmarkEditor.ExportBookmarksToXML(exportXml);
        }

        Console.WriteLine($"Combined bookmarks exported to '{exportXml}'.");
    }
}
