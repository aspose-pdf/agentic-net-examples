// Resize Specific PDF Pages and Shift Origin
//
// Demonstrates how to select a range of pages with PdfPageEditor, resize them to Letter dimensions,
// and move the content origin of a particular page using Aspose.Pdf.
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
        // 1. Use PdfPageEditor only to declare which pages we want to process.
        //    The actual modifications (size and origin) are performed via the
        //    Document API because PdfPageEditor does not expose SetPageSize or
        //    SetPageOrigin members.
        // ---------------------------------------------------------------------
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(inputPath);
        // ProcessPages uses 1‑based indexing.
        editor.ProcessPages = new int[] { 5, 6, 7 };

        // ---------------------------------------------------------------------
        // 2. Load the PDF as a Document to change page dimensions and origin.
        // ---------------------------------------------------------------------
        Document doc = new Document(inputPath);

        // Letter page size in points (1 point = 1/72 inch).
        const float letterWidth = 612f;   // 8.5 * 72
        const float letterHeight = 792f;  // 11 * 72

        // Apply Letter size to pages 5, 6 and 7.
        for (int pageNumber = 5; pageNumber <= 7; pageNumber++)
        {
            Page page = doc.Pages[pageNumber];
            page.PageInfo.Width = letterWidth;
            page.PageInfo.Height = letterHeight;
        }

        // Move the origin of page 6 to (15, 15) points.
        // Use MarginInfo – left and bottom margins shift the content origin.
        Page page6 = doc.Pages[6];
        page6.PageInfo.Margin = new MarginInfo(15, 0, 0, 15); // left, right, top, bottom

        // ---------------------------------------------------------------------
        // 3. Save the modified PDF.
        // ---------------------------------------------------------------------
        doc.Save(outputPath);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
