// Resize Selected PDF Pages with Percentage Margins
//
// Shows how to resize the contents of specific pages in a PDF using Aspose.Pdf's PdfFileEditor with
// 12% margins on each side, then save the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output13.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Create the editor (does not implement IDisposable)
        PdfFileEditor editor = new PdfFileEditor();

        // Pages to resize (Aspose.Pdf uses 1‑based page numbers)
        int[] pagesToResize = new int[] { 3, 5 };

        // Define margins as percentages (12 % on each side)
        // ContentsResizeParameters.Margins(left, right, top, bottom)
        var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(12.0, 12.0, 12.0, 12.0);

        // Resize the contents of the selected pages
        editor.ResizeContents(doc, pagesToResize, resizeParams);

        // Save the modified document
        doc.Save(outputPath);

        Console.WriteLine($"Resized pages saved to '{outputPath}'.");
    }
}
