// Get Rotation of a Specific PDF Page
//
// Shows how to bind a PDF with PdfPageEditor, retrieve the rotation angle of page 8, and write the
// angle to a plain‑text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";          // source PDF
        const string txtPath = "page8_rotation.txt"; // output text file

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF to the editor
            PdfPageEditor editor = new PdfPageEditor();
            editor.BindPdf(pdfPath);

            // Get rotation of page 8 (pages are 1‑based)
            int rotation = editor.GetPageRotation(8);

            // Write the rotation angle to a plain‑text file
            File.WriteAllText(txtPath, rotation.ToString());

            Console.WriteLine($"Page 8 rotation ({rotation}°) written to '{txtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}