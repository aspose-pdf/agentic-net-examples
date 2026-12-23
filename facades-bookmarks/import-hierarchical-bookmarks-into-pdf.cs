// Import Hierarchical Bookmarks into PDF using PdfBookmarkEditor
//
// Shows how to bind a PDF document, import hierarchical bookmarks from an XML file, and save the
// modified PDF using Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "target.pdf";          // input PDF to which bookmarks will be added
        const string xmlPath = "hierarchy.xml";       // XML file containing hierarchical bookmarks
        const string outputPdfPath = "target_with_bookmarks.pdf";

        // Verify that required files exist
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

        // PdfBookmarkEditor does NOT implement IDisposable, so no using block is needed
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the target PDF document
        bookmarkEditor.BindPdf(pdfPath);

        // Import hierarchical bookmarks from the XML file (correct method name)
        bookmarkEditor.ImportBookmarksWithXML(xmlPath);

        // Save the modified PDF to a new file
        bookmarkEditor.Save(outputPdfPath);

        Console.WriteLine($"Bookmarks imported and saved to '{outputPdfPath}'.");
    }
}
