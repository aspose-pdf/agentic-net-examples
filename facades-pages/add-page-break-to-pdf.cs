// Add Page Break to PDF Using PdfFileEditor
//
// Shows how to insert a page break after a specific page in a PDF by using
// PdfFileEditor.AddPageBreak with source and destination file paths.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the source PDF and the output PDF
        const string sourcePath = "input.pdf";
        const string destinationPath = "output_with_break.pdf";
        const int breakAfterPage = 2; // insert a page break after page 2

        // Verify that the source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable, instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // PageBreak constructor requires page number and position (position is ignored for simple breaks)
            var pageBreak = new PdfFileEditor.PageBreak(breakAfterPage, 0.0);

            // Add the page break using the overload that works with file paths
            editor.AddPageBreak(sourcePath, destinationPath, new[] { pageBreak });

            Console.WriteLine($"Page break added. Output saved to '{destinationPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
