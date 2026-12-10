// Get PDF Page Size and Export to CSV
//
// Demonstrates how to bind a PDF with PdfPageEditor, retrieve the width and height of a specific
// page, and write those dimensions to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Globalization;
using Aspose.Pdf.Facades;   // PdfPageEditor facade
using Aspose.Pdf;           // PageSize type

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "page2size.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF to the editor (PdfPageEditor does NOT implement IDisposable)
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(pdfPath);

        // Get size of page 2 (pages are 1‑based)
        PageSize pageSize = editor.GetPageSize(2);
        // The Width and Height properties are floating‑point (float). Convert to int safely.
        int width = (int)Math.Round(pageSize.Width);
        int height = (int)Math.Round(pageSize.Height);

        // Write width and height to CSV
        using (StreamWriter writer = new StreamWriter(csvPath, false))
        {
            writer.WriteLine("Width,Height");
            writer.WriteLine($"{width.ToString(CultureInfo.InvariantCulture)},{height.ToString(CultureInfo.InvariantCulture)}");
        }

        Console.WriteLine($"Page 2 size (Width={width}, Height={height}) written to '{csvPath}'.");
    }
}
