// Resize Pages 3‑5 to Letter Size and Shift Origin of Page 4
//
// Demonstrates how to change the size of specific PDF pages to US Letter dimensions, adjust the
// content origin of a page by modifying margins, and save the result using PdfPageEditor.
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

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // ---------------------------------------------------------------------
        // 1. Resize pages 3‑5 to US Letter size (612 x 792 points).
        // ---------------------------------------------------------------------
        const float letterWidth = 612f;   // 8.5 inches * 72 points/inch
        const float letterHeight = 792f;  // 11 inches * 72 points/inch
        for (int pageNumber = 3; pageNumber <= 5; pageNumber++)
        {
            Page page = doc.Pages[pageNumber];
            page.SetPageSize(letterWidth, letterHeight);
        }

        // ---------------------------------------------------------------------
        // 2. Move the origin of page 4 to (30,10) points.
        //    Aspose.Pdf does not expose a direct SetPageOrigin method; the common
        //    approach is to adjust the page margins which effectively shifts the
        //    content origin.
        // ---------------------------------------------------------------------
        Page page4 = doc.Pages[4];
        page4.PageInfo.Margin = new MarginInfo(30, 10, 0, 0); // Left, Top, Right, Bottom

        // ---------------------------------------------------------------------
        // 3. Save the modified PDF using PdfPageEditor (demonstrates binding).
        // ---------------------------------------------------------------------
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(doc);
            // No additional processing is required – the document is already
            // modified. Save directly.
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
