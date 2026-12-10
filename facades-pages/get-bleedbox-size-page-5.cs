// Retrieve BleedBox Size of PDF Page 5
//
// Demonstrates how to load a PDF with PdfPageEditor, obtain the BleedBox dimensions of page 5, and
// write the coordinates to a plain‑text file.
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
        const string outputTxtPath = "bleedbox_page5.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF with PdfPageEditor (it does not implement IDisposable)
        PdfPageEditor pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPdfPath);

        // Retrieve the BleedBox of page 5.
        // GetPageBoxSize(int page, string pageBoxName) returns a System.Drawing.Rectangle.
        // The box name is a string: "media", "crop", "bleed", "trim" or "art".
        Rectangle bleedBox = pageEditor.GetPageBoxSize(5, "bleed");

        // Calculate upper‑right coordinates from X, Y, Width, Height.
        int llx = bleedBox.X;
        int lly = bleedBox.Y;
        int urx = bleedBox.X + bleedBox.Width;
        int ury = bleedBox.Y + bleedBox.Height;

        // Write the rectangle coordinates to a plain‑text file.
        using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
        {
            writer.WriteLine("BleedBox for page 5:");
            writer.WriteLine($"LLX = {llx}");
            writer.WriteLine($"LLY = {lly}");
            writer.WriteLine($"URX = {urx}");
            writer.WriteLine($"URY = {ury}");
        }

        Console.WriteLine($"Bleed box dimensions saved to '{outputTxtPath}'.");
    }
}
