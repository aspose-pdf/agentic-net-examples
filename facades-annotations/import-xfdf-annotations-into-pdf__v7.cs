// Import XFDF Annotations into PDF
//
// Demonstrates loading a PDF, binding it to PdfAnnotationEditor, importing annotations from an XFDF
// file, and saving the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string xfdfPath       = "annotations.xfdf";
        const string outputPdfPath  = "output.pdf";

        // Verify that required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF file not found: {xfdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // PdfAnnotationEditor does NOT implement IDisposable, so no using block needed
                PdfAnnotationEditor annotEditor = new PdfAnnotationEditor();

                // Bind the loaded Document to the editor
                annotEditor.BindPdf(pdfDoc);

                // Import annotations from the XFDF file – ImportAnnotations expects a string[]
                annotEditor.ImportAnnotations(new[] { xfdfPath });

                // Save the modified PDF
                pdfDoc.Save(outputPdfPath);
            }

            Console.WriteLine($"Annotations imported and PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
