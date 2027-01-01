// Remove Image from Specific PDF Page using PdfContentEditor
//
// Shows how to bind a PDF, delete an image located on page 5 at given coordinates, and save the
// updated document using Aspose.Pdf's PdfContentEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor does not implement IDisposable, so we instantiate it directly.
        PdfContentEditor editor = new PdfContentEditor();

        // Bind the source PDF document.
        editor.BindPdf(inputPath);

        // Define the rectangle that encloses the image to be removed.
        // DeleteImage expects an int[]: [llx, lly, urx, ury]
        int[] imageRect = new int[] { 150, 150, 250, 250 };

        // Remove the image located on page 5 within the specified rectangle.
        editor.DeleteImage(5, imageRect);

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Image removed and PDF saved to '{outputPath}'.");
    }
}