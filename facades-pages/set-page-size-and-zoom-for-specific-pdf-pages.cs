// Set Page Size and Zoom for Specific PDF Pages
//
// Loads a PDF, changes pages 8‑10 to Letter dimensions, applies a 1.2 zoom factor to page 9 by
// scaling its media box, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Load the PDF document (Document implements IDisposable, but explicit using is optional)
        Document pdf = new Document(inputPath);

        // Letter size in points (1 point = 1/72 inch)
        const float letterWidth = 612f;   // 8.5" * 72
        const float letterHeight = 792f;  // 11" * 72

        // ---------------------------------------------------------------------
        // 1. Set pages 8‑10 to Letter size (1‑based page numbers)
        // ---------------------------------------------------------------------
        for (int i = 8; i <= 10 && i <= pdf.Pages.Count; i++)
        {
            Page page = pdf.Pages[i];
            page.PageInfo.Width = letterWidth;
            page.PageInfo.Height = letterHeight;
        }

        // ---------------------------------------------------------------------
        // 2. Apply a 1.2 zoom factor to page 9 only.
        //    Aspose.Pdf does not expose a direct "SetZoom" on PdfPageEditor.
        //    The practical effect of zooming a page in a PDF is to change its
        //    media box dimensions. We therefore scale the width/height by the
        //    desired factor.
        // ---------------------------------------------------------------------
        const float zoomFactor = 1.2f;
        if (pdf.Pages.Count >= 9)
        {
            Page page9 = pdf.Pages[9];
            page9.PageInfo.Width *= zoomFactor;
            page9.PageInfo.Height *= zoomFactor;
        }

        // Save the modified PDF
        pdf.Save(outputPath);
        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
