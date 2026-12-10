// Resize PDF Pages Content with ChangeMediaBox
//
// Demonstrates how to resize the content area of all pages in a PDF to 80% width and 90% height
// while updating the MediaBox using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output10.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Use the first page size to calculate margins that give
        // 80 % width and 90 % height for the content area
        Page firstPage = doc.Pages[1];
        double pageWidth = firstPage.PageInfo.Width;
        double pageHeight = firstPage.PageInfo.Height;

        double leftMargin   = (1.0 - 0.80) / 2.0 * pageWidth;   // 10 % of width
        double rightMargin  = leftMargin;
        double topMargin    = (1.0 - 0.90) / 2.0 * pageHeight;  // 5 % of height
        double bottomMargin = topMargin;

        // Create resize parameters with the calculated margins
        var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(
            leftMargin, rightMargin, topMargin, bottomMargin);

        // Enable ChangeMediaBox as required
        resizeParams.ChangeMediaBox = true;

        // Prepare an array with all page numbers (1‑based indexing)
        int[] pages = Enumerable.Range(1, doc.Pages.Count).ToArray();

        // Perform the resize operation
        PdfFileEditor editor = new PdfFileEditor();
        editor.ResizeContents(doc, pages, resizeParams);

        // Save the resulting PDF
        doc.Save(outputPath);
        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}