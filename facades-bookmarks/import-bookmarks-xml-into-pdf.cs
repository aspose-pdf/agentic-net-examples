// Import Bookmarks from XML into PDF using PdfBookmarkEditor
//
// Demonstrates how to bind a PDF document, import bookmarks from an XML file, and save the updated
// PDF using Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath    = "input.pdf";
        const string xmlPath    = "source.xml";
        const string outputPath = "output.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"Bookmark XML file not found: {xmlPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so a using block is not required.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF document to the editor.
        bookmarkEditor.BindPdf(pdfPath);

        // Import bookmarks from the XML file using the correct method name.
        bookmarkEditor.ImportBookmarksWithXML(xmlPath);

        // Save the updated PDF with the imported bookmarks.
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmarks imported and saved to '{outputPath}'.");
    }
}
