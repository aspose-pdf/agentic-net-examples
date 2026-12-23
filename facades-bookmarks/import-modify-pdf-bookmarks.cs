// Import and Modify PDF Bookmarks with PdfBookmarkEditor
//
// Demonstrates how to bind an existing PDF, import bookmarks from an XML file, rename a specific
// bookmark, and save the updated document using Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmlPath = "import1.xml";
        const string outputPdfPath = "output.pdf";

        // ------------------------------------------------------------
        // 1. Ensure a source PDF exists – create a minimal one with a bookmark.
        // ------------------------------------------------------------
        if (!File.Exists(pdfPath))
        {
            using var seedDoc = new Document();
            seedDoc.Pages.Add();
            // Add an initial bookmark that will be present before import.
            var outline = new OutlineItemCollection(seedDoc.Outlines) { Title = "SectionA" };
            seedDoc.Outlines.Add(outline);
            seedDoc.Save(pdfPath);
        }

        // ------------------------------------------------------------
        // 2. Ensure an import XML file exists – create a simple bookmark XML.
        // ------------------------------------------------------------
        if (!File.Exists(xmlPath))
        {
            // The XML schema expected by PdfBookmarkEditor is the same as the one
            // produced by PdfBookmarkEditor.ExportBookmarksToXML. A minimal example:
            string xmlContent = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Bookmark>
  <Title>SectionA</Title>
  <Action>GoTo</Action>
  <PageNumber>1</PageNumber>
</Bookmark>";
            File.WriteAllText(xmlPath, xmlContent);
        }

        // ------------------------------------------------------------
        // 3. Perform the bookmark edit operations.
        // ------------------------------------------------------------
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF.
            editor.BindPdf(pdfPath);

            // Import bookmarks from the XML file.
            editor.ImportBookmarksWithXML(xmlPath);

            // Rename the bookmark "SectionA" to "SectionAlpha".
            editor.ModifyBookmarks("SectionA", "SectionAlpha");

            // Save the updated PDF.
            editor.Save(outputPdfPath);
        }

        Console.WriteLine($"Bookmarks updated and saved to '{outputPdfPath}'.");
    }
}
