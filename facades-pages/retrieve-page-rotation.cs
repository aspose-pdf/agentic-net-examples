// Get Page Rotation Angle Using PdfPageEditor
//
// Demonstrates how to bind a PDF file and retrieve the rotation angle of a specific page (page 4)
// using Aspose.Pdf.Facades.PdfPageEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // PdfPageEditor provides GetPageRotation (page numbers are 1‑based)
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(pdfPath);

        int pageNumber = 4;
        int rotationAngle = editor.GetPageRotation(pageNumber);

        Console.WriteLine($"Page {pageNumber} rotation angle: {rotationAngle} degrees");
    }
}