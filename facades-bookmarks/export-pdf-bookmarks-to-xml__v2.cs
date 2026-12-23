// Export PDF Bookmarks to XML without Modifying the PDF
//
// Shows how to bind a PDF using PdfBookmarkEditor and export its existing bookmark tree to an XML
// file while keeping the original PDF unchanged.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string exportXmlPath = "export.xml";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does NOT implement IDisposable, so no using block is required
            PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

            // Bind the existing PDF (read‑only operation)
            bookmarkEditor.BindPdf(inputPdfPath);

            // Export the current bookmark tree to an XML file using the correct API name
            bookmarkEditor.ExportBookmarksToXML(exportXmlPath);

            Console.WriteLine($"Bookmarks exported to '{exportXmlPath}'. Original PDF remains unchanged.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during bookmark export: {ex.Message}");
        }
    }
}
