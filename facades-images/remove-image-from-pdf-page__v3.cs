// Remove Specific Image from PDF Using PdfContentEditor
//
// Shows how to bind a PDF with PdfContentEditor, delete an image located at given coordinates on a
// particular page, and save the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor does not implement IDisposable, so we instantiate it directly.
        var editor = new PdfContentEditor();

        // Load (bind) the PDF document.
        editor.BindPdf(inputPath);

        // Remove the image located on page 40.
        // DeleteImage expects a page number and an int[] that defines the image bounds: [llx, lly, urx, ury].
        int[] imageRect = new int[] { 350, 350, 360, 360 }; // left‑lower‑x, left‑lower‑y, upper‑right‑x, upper‑right‑y
        editor.DeleteImage(40, imageRect);

        // Save the cleaned PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Image removed and saved to '{outputPath}'.");
    }
}
