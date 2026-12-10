// Resize PDF Pages with Uniform Margins
//
// Shows how to load a PDF, apply a 10‑point margin to all sides of each page using
// PdfFileEditor.ResizeContents, and save the modified document.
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
        const string outputPath = "output1.pdf";
        const double margin = 10.0; // points for all sides

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Prepare page numbers (Aspose uses 1‑based indexing)
        int[] pages = Enumerable.Range(1, doc.Pages.Count).ToArray();

        // Create resize parameters with the same margin on all sides
        // NOTE: The Margins overload does not support named arguments in the current Aspose.Pdf version.
        // Use positional arguments instead.
        var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(
            margin, // left margin
            margin, // bottom margin
            margin, // right margin
            margin  // top margin
        );

        // Perform the resize operation using the overload that accepts a Document
        PdfFileEditor editor = new PdfFileEditor();
        editor.ResizeContents(doc, pages, resizeParams);

        // Save the modified document
        doc.Save(outputPath);

        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
