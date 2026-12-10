// Resize PDF Pages with Margins and Apply Zoom to a Specific Page
//
// The example loads a PDF, sets 14 % margins on pages 5‑7 using the Document API, then applies a
// 1.1 zoom factor to page 6 with PdfPageEditor, and saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Adjust margins (14 % of page size) for pages 5‑7.
        //    PdfPageEditor does not expose a ResizePageContent method, so we use
        //    the Document API to modify the PageInfo.Margin of each target page.
        // ---------------------------------------------------------------------
        var doc = new Document(inputPath);
        int pageCount = doc.Pages.Count;
        // Ensure the document has at least 7 pages.
        if (pageCount < 7)
        {
            Console.Error.WriteLine("The PDF must contain at least 7 pages.");
            return;
        }

        for (int pageNumber = 5; pageNumber <= 7; pageNumber++)
        {
            var page = doc.Pages[pageNumber];
            // Page dimensions are expressed in points (1/72 inch).
            double width = page.PageInfo.Width;
            double height = page.PageInfo.Height;

            // 14 % margins on each side.
            double left   = width  * 0.14;
            double right  = width  * 0.14;
            double top    = height * 0.14;
            double bottom = height * 0.14;

            page.PageInfo.Margin = new MarginInfo(left, right, top, bottom);
        }

        // Save the intermediate PDF (with updated margins) to a memory stream.
        using (var intermediateStream = new MemoryStream())
        {
            doc.Save(intermediateStream);
            intermediateStream.Position = 0;

            // -----------------------------------------------------------------
            // 2. Apply a zoom factor of 1.1 (110 %) to page 6.
            //    PdfPageEditor supports a Zoom property that works together with
            //    the ProcessPages array to target specific pages.
            // -----------------------------------------------------------------
            using (var editor = new PdfPageEditor())
            {
                editor.BindPdf(intermediateStream);
                editor.ProcessPages = new[] { 6 };   // 1‑based page numbers
                editor.Zoom = 1.1f;                  // 110 % zoom for the selected page(s)
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
