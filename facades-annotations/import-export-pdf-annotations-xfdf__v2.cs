// Import and Export PDF Annotations with PdfAnnotationEditor
//
// Shows how to bind a PDF, import annotations from an XFDF file, and export annotations from a
// specific page range to a new XFDF file using Aspose.Pdf's PdfAnnotationEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // needed for AnnotationType

class Program
{
    static void Main()
    {
        const string pdfPath = "contract_v3.pdf";
        const string importXfdfPath = "contractAnnotations.xfdf";
        const string exportXfdfPath = "contractExport.xfdf";
        const int startPage = 2;
        const int endPage = 6;

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(importXfdfPath))
        {
            Console.Error.WriteLine($"XFDF import file not found: {importXfdfPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor implements IDisposable, so wrap it in a using block
            using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
            {
                // Bind the PDF document to the editor
                editor.BindPdf(pdfPath);

                // Import annotations from the XFDF file into the bound PDF
                editor.ImportAnnotationsFromXfdf(importXfdfPath);

                // Export annotations from pages 2 through 6 to a new XFDF file
                // Disambiguate the overload by casting null to string[] (export all types)
                using (FileStream exportStream = File.Create(exportXfdfPath))
                {
                    editor.ExportAnnotationsXfdf(exportStream, startPage, endPage, (string[])null);
                }
            }

            Console.WriteLine($"Annotations exported to '{exportXfdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
