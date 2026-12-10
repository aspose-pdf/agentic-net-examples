// Retrieve Page 14 Size and Rotation Using PdfPageEditor
//
// Demonstrates how to bind a PDF with PdfPageEditor, obtain the dimensions and rotation of a
// specific page, and export the information to a plain‑text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // for PageSize

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "page14_info.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF to PdfPageEditor (PdfPageEditor does not implement IDisposable)
        PdfPageEditor pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPdfPath);

        // Retrieve size (width & height) of page 14 using Aspose.Pdf.PageSize
        PageSize pageSize = pageEditor.GetPageSize(14);

        // Retrieve rotation of page 14 (0, 90, 180, 270)
        int rotation = pageEditor.GetPageRotation(14);

        // Prepare plain‑text output
        string output = $"Page 14 Size:{Environment.NewLine}" +
                        $"Width  = {pageSize.Width}{Environment.NewLine}" +
                        $"Height = {pageSize.Height}{Environment.NewLine}" +
                        $"Rotation = {rotation} degrees{Environment.NewLine}";

        // Write to text file
        File.WriteAllText(outputTxtPath, output);

        Console.WriteLine($"Page 14 information saved to '{outputTxtPath}'.");
    }
}