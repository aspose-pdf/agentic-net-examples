// Export and Delete PDF Bookmarks
//
// Demonstrates how to bind a PDF, export its bookmarks to an XML file, remove all bookmarks, and
// save the updated PDF using Aspose.Pdf.Facades.PdfBookmarkEditor.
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
        const string exportXmlPath  = "export_before.xml";
        const string outputPdfPath  = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does not implement IDisposable, so no using block needed
            PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

            // Bind the PDF document to the editor
            bookmarkEditor.BindPdf(inputPdfPath);

            // Export existing bookmarks to an XML file (correct method name)
            bookmarkEditor.ExportBookmarksToXML(exportXmlPath);
            Console.WriteLine($"Bookmarks exported to: {exportXmlPath}");

            // Delete all bookmarks from the PDF
            bookmarkEditor.DeleteBookmarks();

            // Save the modified PDF (bookmarks removed)
            bookmarkEditor.Save(outputPdfPath);
            Console.WriteLine($"PDF saved without bookmarks to: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
