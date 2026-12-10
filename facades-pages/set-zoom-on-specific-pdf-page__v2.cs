// Set Zoom on Specific PDF Page
//
// Shows how to use Aspose.Pdf.Facades.PdfPageEditor to apply a 1.5 zoom factor to page 21 of a PDF
// and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "zoomed_output.pdf";
        const int pageNumber = 21;
        const float zoomFactor = 1.5f; // 1.0 = 100%

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (var editor = new PdfPageEditor())
            {
                editor.BindPdf(inputPath);
                // Target the specific page(s) to edit
                editor.ProcessPages = new[] { pageNumber };
                // Apply the zoom factor
                editor.Zoom = zoomFactor;
                // Save the modified PDF
                editor.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
