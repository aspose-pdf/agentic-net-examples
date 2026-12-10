// Export PDF Page Size and Rotation to CSV
//
// Demonstrates how to bind a PDF with PdfPageEditor, retrieve the width, height and rotation of the
// first page, and write this information to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.Globalization;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page_info.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF file to PdfPageEditor (no using needed – PdfPageEditor is not IDisposable)
        PdfPageEditor pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPdfPath);

        // Retrieve size (width & height) of page 1
        // GetPageSize returns a System.Drawing.SizeF (width, height in points)
        var pageSize = pageEditor.GetPageSize(1);
        float width = pageSize.Width;
        float height = pageSize.Height;

        // Retrieve rotation of page 1 (in degrees)
        int rotation = pageEditor.GetPageRotation(1);

        // Export the information to a CSV file
        using (StreamWriter writer = new StreamWriter(outputCsvPath, false, System.Text.Encoding.UTF8))
        {
            // CSV header
            writer.WriteLine("PageNumber,Width,Height,Rotation");

            // CSV data row for page 1
            writer.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "1,{0},{1},{2}",
                width, height, rotation));
        }

        Console.WriteLine($"Page 1 size and rotation exported to '{outputCsvPath}'.");
    }
}