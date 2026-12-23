// Extract PDF Bookmarks to XML with PdfBookmarkEditor
//
// Shows how to bind a PDF using PdfBookmarkEditor, extract its bookmarks, and generate an XML file
// containing each bookmark's title and page number.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputXmlPath = "bookmarks.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // PdfBookmarkEditor does NOT implement IDisposable, so we do not use a using block.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPdfPath);

        // Extract the bookmarks (returns a Bookmarks collection).
        Bookmarks bookmarks = bookmarkEditor.ExtractBookmarks();

        // Prepare the XML document.
        XDocument xmlDoc = new XDocument(new XElement("Bookmarks"));

        // Recursive processing of the Facade bookmark model.
        void ProcessBookmarkCollection(Bookmarks collection, XElement parentElement)
        {
            foreach (Bookmark bm in collection)
            {
                // Create an XML element for the current bookmark.
                XElement bmElement = new XElement(
                    "Bookmark",
                    new XAttribute("Title", bm.Title ?? string.Empty),
                    new XAttribute("PageNumber", bm.PageNumber)
                );

                parentElement.Add(bmElement);

                // Process child bookmarks, if any (ChildItems is the correct property).
                if (bm.ChildItems != null && bm.ChildItems.Count > 0)
                {
                    ProcessBookmarkCollection(bm.ChildItems, bmElement);
                }
            }
        }

        ProcessBookmarkCollection(bookmarks, xmlDoc.Root);

        // Save the XML file.
        xmlDoc.Save(outputXmlPath);
        Console.WriteLine($"Bookmarks extracted to XML: {outputXmlPath}");
    }
}
