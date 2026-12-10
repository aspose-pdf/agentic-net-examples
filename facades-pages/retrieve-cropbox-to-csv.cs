// Retrieve CropBox of a PDF Page and Export to CSV
//
// Shows how to open a PDF with PdfPageEditor, obtain the crop box of page 4, and write its
// coordinates and dimensions to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page4_cropbox.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // PdfPageEditor does not implement IDisposable, so we instantiate it directly.
        var pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPdfPath);

        // GetPageBoxSize expects the page number (1‑based) and the box name as a string.
        // Valid box names: "media", "crop", "bleed", "trim", "art".
        // It returns a System.Drawing.Rectangle (X, Y, Width, Height).
        Rectangle cropBox = pageEditor.GetPageBoxSize(4, "crop");

        // Calculate the lower‑left (LL) and upper‑right (UR) coordinates.
        double llx = cropBox.X;
        double lly = cropBox.Y;
        double urx = cropBox.X + cropBox.Width;
        double ury = cropBox.Y + cropBox.Height;
        double width = cropBox.Width;
        double height = cropBox.Height;

        // Write the dimensions to a CSV file.
        using (var writer = new StreamWriter(outputCsvPath, false))
        {
            writer.WriteLine("Page,Box,LLX,LLY,URX,URY,Width,Height");
            writer.WriteLine($"4,CropBox,{llx},{lly},{urx},{ury},{width},{height}");
        }

        // Optionally close the editor (not strictly required but good practice).
        pageEditor.Close();

        Console.WriteLine($"CropBox of page 4 written to '{outputCsvPath}'.");
    }
}
