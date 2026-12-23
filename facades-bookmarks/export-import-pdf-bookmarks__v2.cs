// Export and Import PDF Bookmarks with PdfBookmarkEditor
//
// Demonstrates how to bind a PDF, export its existing bookmarks to an XML file, import additional
// bookmarks from another XML, and save the updated PDF using Aspose.Pdf.Facades.PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf      = "input.pdf";
        const string exportXml     = "export_initial.xml";
        const string supplementXml = "supplement.xml";
        const string outputPdf     = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(supplementXml))
        {
            Console.Error.WriteLine($"Supplement XML not found: {supplementXml}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does NOT implement IDisposable, so do not use a using block
            PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

            // Bind the PDF document to the editor
            bookmarkEditor.BindPdf(inputPdf);

            // Export current bookmarks to an XML file (correct method name)
            bookmarkEditor.ExportBookmarksToXML(exportXml);
            Console.WriteLine($"Exported initial bookmarks to '{exportXml}'.");

            // Import additional bookmarks from the supplement XML (correct method name)
            bookmarkEditor.ImportBookmarksWithXML(supplementXml);
            Console.WriteLine($"Imported bookmarks from '{supplementXml}'.");

            // Save the PDF with the updated bookmark structure
            bookmarkEditor.Save(outputPdf);
            Console.WriteLine($"Saved PDF with updated bookmarks to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}