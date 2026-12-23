// Merge PDF Bookmarks from Multiple XML Files
//
// Shows how to bind a PDF, import bookmarks from two XML batches using PdfBookmarkEditor, and save
// the resulting PDF with merged bookmarks.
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
        const string outputPath = "output.pdf";
        const string batch1Xml = "batch1.xml";
        const string batch2Xml = "batch2.xml";

        // Verify required files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(batch1Xml))
        {
            Console.Error.WriteLine($"Bookmark file not found: {batch1Xml}");
            return;
        }
        if (!File.Exists(batch2Xml))
        {
            Console.Error.WriteLine($"Bookmark file not found: {batch2Xml}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so no using block is needed
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the source PDF document
        bookmarkEditor.BindPdf(pdfPath);

        // Import bookmarks from the first XML batch
        bookmarkEditor.ImportBookmarksWithXML(batch1Xml);

        // Import additional bookmarks from the second XML batch
        bookmarkEditor.ImportBookmarksWithXML(batch2Xml);

        // Save the PDF with the merged bookmarks
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmarks merged and saved to '{outputPath}'.");
    }
}
