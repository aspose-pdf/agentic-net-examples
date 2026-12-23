// Extract PDF Bookmarks and Save as XML Summary
//
// Shows how to bind a PDF with PdfBookmarkEditor, extract its flat bookmark collection, and
// generate an XML file containing each bookmark's title and page number.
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
        const string pdfPath = "input.pdf";
        const string xmlPath = "summary.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Use a using‑statement to ensure the editor is closed/disposed
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the PDF file to the editor
            bookmarkEditor.BindPdf(pdfPath);

            // Extract the flat collection of bookmarks (facade model)
            Bookmarks bookmarks = bookmarkEditor.ExtractBookmarks();

            // Build the XML document
            XElement root = new XElement("Bookmarks");

            foreach (Bookmark bm in bookmarks)
            {
                // Facade Bookmark exposes Title and PageNumber (not DestinationPageNumber)
                string title = bm.Title ?? string.Empty;
                int page = bm.PageNumber;

                XElement bmElement = new XElement("Bookmark",
                    new XAttribute("Title", title),
                    new XAttribute("Page", page));

                root.Add(bmElement);
            }

            XDocument xmlDoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            xmlDoc.Save(xmlPath);

            Console.WriteLine($"Bookmark summary saved to '{xmlPath}'.");
        }
    }
}
