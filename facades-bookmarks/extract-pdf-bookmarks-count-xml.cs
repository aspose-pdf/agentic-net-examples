// Extract PDF Bookmarks and Write Count to XML
//
// Shows how to bind a PDF with PdfBookmarkEditor, extract its bookmarks, count them, and generate a
// simple XML report containing the bookmark count.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportXmlPath = "count_report.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor implements IDisposable – wrap it in a using block.
            using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
            {
                // Bind the PDF document to the editor.
                bookmarkEditor.BindPdf(inputPdfPath);

                // Extract the bookmark collection from the bound PDF.
                var bookmarks = bookmarkEditor.ExtractBookmarks();

                // Count the top‑level bookmarks (the collection includes all entries).
                int bookmarkCount = bookmarks?.Count ?? 0;

                // Create a simple XML report with the count.
                XDocument report = new XDocument(
                    new XElement("BookmarkReport",
                        new XElement("FileName", Path.GetFileName(inputPdfPath)),
                        new XElement("BookmarkCount", bookmarkCount)
                    )
                );

                // Save the XML report.
                report.Save(reportXmlPath);
                Console.WriteLine($"Bookmark count ({bookmarkCount}) written to '{reportXmlPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}