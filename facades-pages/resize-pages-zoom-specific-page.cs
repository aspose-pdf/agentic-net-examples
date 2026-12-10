// Resize Pages 9‑11 to Letter Size and Zoom Page 10
//
// Demonstrates how to change the size of selected PDF pages to Letter dimensions and apply a zoom
// factor to a single page using Aspose.Pdf and PdfPageEditor.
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
        // 1. Change the page size of pages 9‑11 to Letter (8.5" x 11").
        //    PdfPageEditor no longer exposes SetPageSize, so we use the Document
        //    API (PageInfo.Width / Height) which works with 1‑based page indexes.
        // ---------------------------------------------------------------------
        var doc = new Document(inputPath);
        const float width = 8.5f * 72f;   // 1 inch = 72 points
        const float height = 11f * 72f;

        for (int i = 9; i <= 11 && i <= doc.Pages.Count; i++)
        {
            doc.Pages[i].PageInfo.Width = width;
            doc.Pages[i].PageInfo.Height = height;
        }

        // Save the modified document to a memory stream – PdfPageEditor works on a
        // stream or a file path, and using a stream avoids writing an intermediate
        // file to disk.
        using (var tempStream = new MemoryStream())
        {
            doc.Save(tempStream);
            tempStream.Position = 0;

            // -----------------------------------------------------------------
            // 2. Apply a zoom factor of 1.4 only to page 10.
            //    PdfPageEditor provides a Zoom property that works together with
            //    the ProcessPages array (1‑based page numbers).
            // -----------------------------------------------------------------
            using (var editor = new PdfPageEditor())
            {
                editor.BindPdf(tempStream);
                editor.ProcessPages = new int[] { 10 };
                editor.Zoom = 1.4f; // Zoom factor (float)
                editor.Save(outputPath);
            }
        }
    }
}
