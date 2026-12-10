// Resize Selected PDF Pages with Absolute Margins
//
// Demonstrates how to resize the contents of specific pages (2 and 4) in a PDF by applying 10‑point
// absolute margins using PdfFileEditor.ResizeContents.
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
        const string outputPath = "output12.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Pages to resize (2 and 4)
        int[] pages = new int[] { 2, 4 };

        // Absolute margins in points
        double leftMargin = 10;
        double bottomMargin = 10;
        double rightMargin = 10;
        double topMargin = 10;

        // Load the PDF document
        using var document = new Document(inputPath);

        // Create resize parameters (left, bottom, right, top)
        var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(leftMargin, bottomMargin, rightMargin, topMargin);

        // Resize contents of the selected pages
        var editor = new PdfFileEditor();
        editor.ResizeContents(document, pages, resizeParams);

        // Save the modified document
        document.Save(outputPath);

        Console.WriteLine($"Resized pages saved to '{outputPath}'.");
    }
}
