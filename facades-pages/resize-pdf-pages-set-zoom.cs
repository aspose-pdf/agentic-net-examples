// Resize PDF Pages to Letter Size and Apply Zoom
//
// Demonstrates how to change the size of specific PDF pages to Letter dimensions and apply a zoom
// factor to a page using Aspose.Pdf's Document and PdfPageEditor classes.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfPageEditor lives in this namespace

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

        // Define Letter page size in points (1 point = 1/72 inch).
        const float letterWidth = 612f;   // 8.5 * 72
        const float letterHeight = 792f;  // 11 * 72

        // Change the size of pages 6 through 8 to Letter.
        for (int pageNum = 6; pageNum <= 8 && pageNum <= doc.Pages.Count; pageNum++)
        {
            doc.Pages[pageNum].SetPageSize(letterWidth, letterHeight);
        }

        // Apply a zoom factor of 0.8 to page 7 using PdfPageEditor.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Bind the already‑modified document (no need to reload the file).
            editor.BindPdf(doc);

            if (doc.Pages.Count >= 7)
            {
                editor.ProcessPages = new int[] { 7 }; // target page(s)
                editor.Zoom = 0.8f;                     // 80% zoom
            }

            // Save the final PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
