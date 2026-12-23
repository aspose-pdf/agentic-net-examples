// Export and Import PDF Bookmarks with PdfBookmarkEditor
//
// Shows how to bind a PDF, export its existing bookmarks to an XML file, import additional
// bookmarks from another XML file, and save the updated PDF using
// Aspose.Pdf.Facades.PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string beforeXml = "before_import.xml";
        const string addXml = "add.xml";
        const string outputPdf = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(addXml))
        {
            Console.Error.WriteLine($"Bookmarks XML to import not found: {addXml}");
            return;
        }

        // PdfBookmarkEditor implements IDisposable, so use a using block
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the source PDF document
            editor.BindPdf(inputPdf);

            // Export current bookmarks to an XML file before importing new ones
            editor.ExportBookmarksToXML(beforeXml);
            Console.WriteLine($"Exported existing bookmarks to '{beforeXml}'.");

            // Import additional bookmarks from the provided XML file
            editor.ImportBookmarksWithXML(addXml);
            Console.WriteLine($"Imported bookmarks from '{addXml}'.");

            // Save the PDF with the updated bookmark structure
            editor.Save(outputPdf);
            Console.WriteLine($"Saved updated PDF to '{outputPdf}'.");
        }
    }
}
