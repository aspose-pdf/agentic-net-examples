// Export, Modify, and Re‑import PDF Bookmarks using PdfBookmarkEditor
//
// Demonstrates how to bind a PDF, export its bookmarks to an XML snapshot, edit a bookmark title,
// import the modified XML back, and re‑export the updated bookmarks.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the input PDF and the XML snapshots
        const string inputPdfPath = "input.pdf";
        const string snapshotXmlPath = "snapshot.xml";
        const string modifiedXmlPath = "modified_snapshot.xml";
        const string updatedXmlPath = "updated_snapshot.xml";

        // Ensure the input PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // PdfBookmarkEditor implements IDisposable, so use a using block
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the PDF document to the editor
            bookmarkEditor.BindPdf(inputPdfPath);

            // Export the current bookmarks to snapshot.xml (instance method)
            bookmarkEditor.ExportBookmarksToXML(snapshotXmlPath);
            Console.WriteLine($"Bookmarks exported to: {snapshotXmlPath}");

            // Load the exported XML, modify the title of the first bookmark
            XDocument xmlDoc = XDocument.Load(snapshotXmlPath);
            XElement titleElement = xmlDoc.Descendants("Title").FirstOrDefault();
            if (titleElement != null)
            {
                titleElement.Value = "New Bookmark Title";
                Console.WriteLine("First bookmark title modified.");
            }
            else
            {
                Console.WriteLine("No <Title> element found in the bookmark XML.");
            }

            // Save the modified XML to a temporary file
            xmlDoc.Save(modifiedXmlPath);
            Console.WriteLine($"Modified bookmarks saved to: {modifiedXmlPath}");

            // Import the modified bookmarks back into the PDF (instance method)
            bookmarkEditor.ImportBookmarksWithXML(modifiedXmlPath);
            Console.WriteLine("Modified bookmarks imported back into the PDF.");

            // Re‑export the updated bookmarks to updated_snapshot.xml
            bookmarkEditor.ExportBookmarksToXML(updatedXmlPath);
            Console.WriteLine($"Updated bookmarks exported to: {updatedXmlPath}");
        }
    }
}
