// Extract PDF Bookmarks to XML with PdfBookmarkEditor
//
// Shows how to bind a PDF using PdfBookmarkEditor, extract its bookmarks, and write each bookmark's
// title and page number into an XML file.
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
        const string outputXmlPath = "titles_pages.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF to the bookmark editor and extract the bookmarks
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPdfPath);

            // The facade returns a Bookmarks collection (each item is a Bookmark)
            Bookmarks allBookmarks = bookmarkEditor.ExtractBookmarks();

            // Build XML document
            XElement root = new XElement("Bookmarks");
            ProcessBookmarks(allBookmarks, root);

            new XDocument(root).Save(outputXmlPath);
        }

        Console.WriteLine($"Bookmarks saved to '{outputXmlPath}'.");
    }

    // Recursively add bookmarks (including children) to the XML tree
    static void ProcessBookmarks(Bookmarks bookmarks, XElement xmlParent)
    {
        foreach (Bookmark bm in bookmarks)
        {
            XElement bmElement = new XElement("Bookmark",
                new XElement("Title", bm.Title ?? string.Empty),
                new XElement("PageNumber", bm.PageNumber));

            xmlParent.Add(bmElement);

            // ChildItems holds nested bookmarks; it may be null or empty
            if (bm.ChildItems != null && bm.ChildItems.Count > 0)
            {
                ProcessBookmarks(bm.ChildItems, bmElement);
            }
        }
    }
}
