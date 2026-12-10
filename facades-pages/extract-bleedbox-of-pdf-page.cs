// Extract BleedBox of a PDF Page Using PdfPageEditor
//
// Demonstrates loading a PDF with PdfPageEditor, retrieving the BleedBox of page 3, and saving its
// coordinates to a text file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "bleed_box_page3.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does not implement IDisposable, so a using block is not required.
        PdfPageEditor editor = new PdfPageEditor();

        // Load the PDF document.
        editor.BindPdf(inputPath);

        // Page numbers are 1‑based. Retrieve the BleedBox of page 3 using the string name.
        // GetPageBoxSize returns a System.Drawing.Rectangle (X, Y, Width, Height).
        Rectangle bleedRect = editor.GetPageBoxSize(3, "bleed");

        // Calculate lower‑left (LL) and upper‑right (UR) coordinates.
        int llx = bleedRect.X;
        int lly = bleedRect.Y;
        int urx = bleedRect.X + bleedRect.Width;
        int ury = bleedRect.Y + bleedRect.Height;

        // Format the rectangle values.
        string result = $"BleedBox of page 3:{Environment.NewLine}" +
                        $"LLX = {llx}{Environment.NewLine}" +
                        $"LLY = {lly}{Environment.NewLine}" +
                        $"URX = {urx}{Environment.NewLine}" +
                        $"URY = {ury}{Environment.NewLine}";

        // Write the values to a text file.
        File.WriteAllText(outputPath, result);

        Console.WriteLine($"Bleed box values saved to '{outputPath}'.");
    }
}
