// Resize PDF Pages with 15% Margins
//
// Shows how to load a PDF, compute 15% margins from the first page size, and resize the contents of
// all pages using Aspose.Pdf's PdfFileEditor.ResizeContents.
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
        const string outputPath = "output2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Prepare page numbers (Aspose uses 1‑based indexing)
        int[] pages = Enumerable.Range(1, doc.Pages.Count).ToArray();

        // Calculate 15% margins based on the first page size (used for all pages)
        Page firstPage = doc.Pages[1];
        double left   = firstPage.PageInfo.Width  * 0.15;
        double bottom = firstPage.PageInfo.Height * 0.15;
        double right  = firstPage.PageInfo.Width  * 0.15;
        double top    = firstPage.PageInfo.Height * 0.15;

        // Create the resize parameters with the calculated margins
        var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(left, bottom, right, top);

        // Apply the resize to the selected pages
        PdfFileEditor editor = new PdfFileEditor();
        editor.ResizeContents(doc, pages, resizeParams);

        // Save the modified document
        doc.Save(outputPath);

        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
