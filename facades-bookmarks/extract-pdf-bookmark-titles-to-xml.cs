// Extract PDF Bookmark Titles to XML
//
// Shows how to bind a PDF with PdfBookmarkEditor, extract its bookmarks, recursively collect each
// title, and write the titles to an XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputXml = "extracted_titles.xml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load PDF and access its bookmarks using the Facade API
            using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
            {
                editor.BindPdf(inputPdf);
                // The Facade model provides a Bookmarks collection, not BookmarkCollection
                Bookmarks allBookmarks = editor.ExtractBookmarks();

                // Collect all bookmark titles recursively
                List<string> titles = new List<string>();
                CollectTitles(allBookmarks, titles);

                // Build XML document
                XDocument doc = new XDocument(
                    new XElement("Bookmarks",
                        titles.ConvertAll(t => new XElement("Title", t))
                    )
                );

                // Save XML
                doc.Save(outputXml);
                Console.WriteLine($"Bookmark titles saved to '{outputXml}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Recursively traverse the Facade bookmark collection
    static void CollectTitles(IEnumerable<Bookmark> collection, List<string> titles)
    {
        foreach (Bookmark bm in collection)
        {
            if (!string.IsNullOrEmpty(bm.Title))
                titles.Add(bm.Title);

            // ChildItems is also an IEnumerable<Bookmark>
            if (bm.ChildItems != null && bm.ChildItems.Count > 0)
                CollectTitles(bm.ChildItems, titles);
        }
    }
}
