using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor implements IDisposable, but a using block is optional for this example.
        var editor = new PdfPageEditor();

        // Load the PDF document
        editor.BindPdf(inputPath);

        // Specify the pages to edit (1‑based indexing)
        editor.ProcessPages = new[] { 55, 56, 57 };

        // Apply Bottom vertical alignment and 0.9 zoom
        editor.VerticalAlignmentType = VerticalAlignment.Bottom;
        editor.Zoom = 0.9f;

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"Pages 55‑57 updated and saved to '{outputPath}'.");
    }
}
