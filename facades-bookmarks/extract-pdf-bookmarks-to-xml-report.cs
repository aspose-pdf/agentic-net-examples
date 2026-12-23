// Extract PDF Bookmarks and Export to XML
//
// Shows how to bind a PDF with PdfBookmarkEditor, extract its bookmarks, and generate an XML report
// containing each bookmark's title and page number.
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
        const string inputPdf = "input.pdf";
        const string outputXml = "pages_report.xml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfBookmarkEditor implements IDisposable, so we ensure proper cleanup.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the PDF document to the editor.
            bookmarkEditor.BindPdf(inputPdf);

            // Extract the collection of bookmarks.
            var bookmarks = bookmarkEditor.ExtractBookmarks();

            // Create the root XML element.
            XElement root = new XElement("Bookmarks");

            // Process each top‑level bookmark recursively.
            foreach (var bm in bookmarks)
            {
                ProcessBookmark(bm, root);
            }

            // Save the XML report.
            XDocument doc = new XDocument(root);
            doc.Save(outputXml);
            Console.WriteLine($"Bookmark report saved to '{outputXml}'.");
        }
    }

    // Recursively converts a bookmark and its children into XML elements.
    static void ProcessBookmark(Aspose.Pdf.Facades.Bookmark bm, XElement parentXml)
    {
        // In the Facade model the page number is stored in the PageNumber property.
        int pageNumber = bm.PageNumber;

        XElement bmElement = new XElement("Bookmark",
            new XAttribute("Title", bm.Title ?? string.Empty),
            new XAttribute("Page", pageNumber > 0 ? pageNumber.ToString() : "Unknown")
        );

        parentXml.Add(bmElement);

        // Recurse into child bookmarks, if any.
        if (bm.ChildItems != null && bm.ChildItems.Count > 0)
        {
            foreach (var child in bm.ChildItems)
            {
                ProcessBookmark(child, bmElement);
            }
        }
    }
}
