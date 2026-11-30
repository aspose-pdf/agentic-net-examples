using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_moved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does not implement IDisposable, instantiate directly
        var editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Determine the actual page count and clamp the target page number
        int totalPages = editor.GetPages();
        int targetPage = Math.Min(2, totalPages); // page numbers are 1‑based

        // Select the page(s) to affect
        editor.ProcessPages = new[] { targetPage };

        // Move the origin by the required offsets (no page argument in this overload)
        editor.MovePosition(20f, 30f);

        // Save the modified PDF
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Page {targetPage} origin moved and saved to '{outputPath}'.");
    }
}
