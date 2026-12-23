// Import, Delete, and Export PDF Bookmarks with PdfBookmarkEditor
//
// Demonstrates how to bind a PDF, import a bookmark hierarchy from XML, remove a specific bookmark,
// and export the updated list back to XML using Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";          // PDF to which bookmarks will be applied
        const string importXmlPath = "hierarchy.xml"; // Source bookmark hierarchy
        const string exportXmlPath = "final.xml";     // Destination for the updated bookmark list
        const string bookmarkToDelete = "Draft";      // Title of the bookmark to remove

        // Verify that required files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(importXmlPath))
        {
            Console.Error.WriteLine($"Import XML not found: {importXmlPath}");
            return;
        }

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the PDF document to the editor
            bookmarkEditor.BindPdf(pdfPath);

            // Import bookmarks from the provided XML hierarchy (correct method name)
            bookmarkEditor.ImportBookmarksWithXML(importXmlPath);

            // Delete the bookmark with the specified title (single‑argument overload)
            bookmarkEditor.DeleteBookmarks(bookmarkToDelete);

            // Export the resulting bookmark structure to the final XML file (correct method name)
            bookmarkEditor.ExportBookmarksToXML(exportXmlPath);
        }

        Console.WriteLine($"Bookmarks processed. Final list saved to '{exportXmlPath}'.");
    }
}
