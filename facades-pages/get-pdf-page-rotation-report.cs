// Get PDF Page Rotation Angle and Save to Report
//
// Demonstrates loading a PDF with PdfPageEditor, retrieving the rotation angle of page 5, and
// writing the value to a plain‑text report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string reportPath = "rotation_report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // PdfPageEditor does not implement IDisposable, so no using block
            PdfPageEditor editor = new PdfPageEditor();
            editor.BindPdf(inputPdf);

            // Page numbers are 1‑based in Aspose.Pdf
            int pageNumber = 5;
            int rotationAngle = editor.GetPageRotation(pageNumber);

            string report = $"Page {pageNumber} rotation angle: {rotationAngle} degrees";
            File.WriteAllText(reportPath, report);

            Console.WriteLine($"Report saved to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}