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
