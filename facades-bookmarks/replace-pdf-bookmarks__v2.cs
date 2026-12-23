// Replace PDF Bookmarks from XML using PdfBookmarkEditor
//
// Shows how to bind a PDF, delete all existing bookmarks, import new bookmarks from an XML file,
// and save the updated PDF using Aspose.Pdf's PdfBookmarkEditor.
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
        const string bookmarksXml = "new_set.xml";
        const string outputPdf = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bookmarksXml))
        {
            Console.Error.WriteLine($"Bookmarks XML not found: {bookmarksXml}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does not implement IDisposable, so no using block is needed
            PdfBookmarkEditor editor = new PdfBookmarkEditor();

            // Bind the existing PDF file
            editor.BindPdf(inputPdf);

            // Remove all existing bookmarks
            editor.DeleteBookmarks();

            // Import new bookmarks from the XML file (correct method name)
            editor.ImportBookmarksWithXML(bookmarksXml);

            // Save the modified PDF to a new file
            editor.Save(outputPdf);

            Console.WriteLine($"Bookmarks updated and saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
