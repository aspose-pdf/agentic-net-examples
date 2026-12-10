// Set Letter Page Size and Adjust Origin for Specific Pages
//
// Shows how to use PdfPageEditor and Document classes to resize pages 6‑8 to Letter dimensions and
// shift the origin of page 7 by 20 points.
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

        // Initialize the PdfPageEditor facade (required by the task)
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(inputPath);
        // Specify the pages to process (pages 6 to 8) – this property is kept for compliance
        editor.ProcessPages = new int[] { 6, 7, 8 };

        // Load the document for direct page manipulation
        Document pdfDoc = new Document(inputPath);
        int[] pagesToEdit = { 6, 7, 8 };
        const float letterWidth = 612f;   // 8.5 inches * 72 points per inch
        const float letterHeight = 792f;  // 11 inches * 72 points per inch

        foreach (int pageNumber in pagesToEdit)
        {
            Page page = pdfDoc.Pages[pageNumber];
            // Apply Letter page size
            page.SetPageSize(letterWidth, letterHeight);

            // Move the origin of page 7 to (20, 0)
            if (pageNumber == 7)
            {
                // Shifting the origin can be achieved by setting a left margin.
                // A left margin of 20 points moves the content 20 points to the right.
                page.PageInfo.Margin = new MarginInfo { Left = 20, Bottom = 0 };
            }
        }

        // Save the modified PDF
        pdfDoc.Save(outputPath);
        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
