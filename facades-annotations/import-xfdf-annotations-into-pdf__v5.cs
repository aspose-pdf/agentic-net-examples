// Import XFDF Annotations into PDF using PdfAnnotationEditor
//
// Shows how to load a PDF, bind it to a PdfAnnotationEditor, import annotations from an XFDF file,
// and save the updated PDF.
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
        const string pdfPath = "input.pdf";
        const string xfdfPath = "annotations.xfdf";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF file not found: {xfdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal.
            using (Document pdfDoc = new Document(pdfPath))
            {
                // Create the annotation editor (does NOT implement IDisposable, so no using).
                PdfAnnotationEditor annotEditor = new PdfAnnotationEditor();

                // Bind the loaded PDF to the editor.
                annotEditor.BindPdf(pdfDoc);

                // Import annotations from the XFDF file. The ImportAnnotations overload expects a string[]
                // (an array of XFDF file paths), so we wrap the single path in an array.
                annotEditor.ImportAnnotations(new[] { xfdfPath });

                // Save the modified PDF.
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
