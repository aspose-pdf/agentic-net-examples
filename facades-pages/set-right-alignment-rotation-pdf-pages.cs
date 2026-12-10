// Set Right Alignment and 270° Rotation on PDF Pages
//
// Demonstrates how to use PdfPageEditor to apply right horizontal alignment and a 270-degree
// rotation to specific pages (52‑54) of a PDF and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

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

        try
        {
            // Use PdfPageEditor with ProcessPages to target specific pages
            using (PdfPageEditor editor = new PdfPageEditor())
            {
                editor.BindPdf(inputPath);

                // Pages 52‑54 (1‑based indexing)
                editor.ProcessPages = new int[] { 52, 53, 54 };

                // Set horizontal alignment to Right for the selected pages
                editor.HorizontalAlignment = HorizontalAlignment.Right;

                // Set rotation to 270° for the selected pages (allowed values: 0, 90, 180, 270)
                editor.Rotation = 270;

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
