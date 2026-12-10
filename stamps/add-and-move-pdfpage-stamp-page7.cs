// Add and Move a PdfPageStamp on Page 7
//
// The example creates a one‑page PDF to use as a stamp, adds a PdfPageStamp to page 7 of an
// existing document with a specific height, then demonstrates how to reposition the stamp by
// removing the original annotation and adding a new one at different coordinates.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // Added for TextFragment and FontStyles

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string inputPdf   = "input.pdf";
        const string stampSourcePdf = "stamp_source.pdf"; // temporary PDF used as a stamp
        const string stampedPdf = "stamped_page7.pdf";
        const string movedPdf   = "moved_stamp_page7.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // -------------------------------------------------
        // 1. Create a one‑page PDF that will be used as the stamp
        // -------------------------------------------------
        CreateStampSource(stampSourcePdf);

        // -------------------------------------------------
        // 2. Add a PdfPageStamp to page 7 and set its Height
        // -------------------------------------------------
        var doc = new Document(inputPdf);
        // Ensure the document has at least 7 pages
        while (doc.Pages.Count < 7)
        {
            doc.Pages.Add();
        }

        var pageStamp = new PdfPageStamp(stampSourcePdf, 1)
        {
            Height = 100,               // set desired height (points)
            // Position the stamp – you can also use HorizontalAlignment/VerticalAlignment
            XIndent = 0,
            YIndent = 0
        };
        // Add the stamp to page 7 (pages are 1‑based)
        doc.Pages[7].AddStamp(pageStamp);
        doc.Save(stampedPdf);
        Console.WriteLine($"Stamp added and saved to '{stampedPdf}'.");

        // -------------------------------------------------
        // 3. "Move" the previously added stamp on page 7
        // -------------------------------------------------
        // In the core API a stamp cannot be moved after it is applied.
        // The usual approach is to remove the existing stamp annotation and add a new one with the new coordinates.
        var stampedDoc = new Document(stampedPdf);
        var targetPage = stampedDoc.Pages[7];

        // Remove any existing StampAnnotation objects on the page
        for (int i = targetPage.Annotations.Count; i >= 1; i--)
        {
            if (targetPage.Annotations[i] is StampAnnotation)
                targetPage.Annotations.Delete(i);
        }

        // Add a new stamp with the desired position (example coordinates)
        var movedStamp = new PdfPageStamp(stampSourcePdf, 1)
        {
            XIndent = 50,   // new X position (points)
            YIndent = 200,  // new Y position (points)
            Height = 100    // keep the same height
        };
        targetPage.AddStamp(movedStamp);
        stampedDoc.Save(movedPdf);
        Console.WriteLine($"Stamp moved and saved to '{movedPdf}'.");
    }

    // Helper method to create a simple one‑page PDF that will be used as a stamp source.
    private static void CreateStampSource(string path)
    {
        using (var stampDoc = new Document())
        {
            var page = stampDoc.Pages.Add();
            var tf = new TextFragment("STAMP")
            {
                TextState = { FontSize = 48, FontStyle = FontStyles.Bold, ForegroundColor = Color.Red }
            };
            page.Paragraphs.Add(tf);
            stampDoc.Save(path);
        }
    }
}
