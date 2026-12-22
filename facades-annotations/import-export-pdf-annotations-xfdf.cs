// Import and Export PDF Annotations via XFDF
//
// Shows how to bind a PDF with PdfAnnotationEditor, import annotations from an XFDF file, and
// export the updated annotations back to a new XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "proposal.pdf";
        const string importXfdfPath = "proposal.xfdf";
        const string exportXfdfPath = "roundtrip.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        if (!File.Exists(importXfdfPath))
        {
            Console.Error.WriteLine($"XFDF to import not found: {importXfdfPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor does not implement IDisposable, so no using block is required
            PdfAnnotationEditor editor = new PdfAnnotationEditor();

            // Bind the PDF document to the editor
            editor.BindPdf(pdfPath);

            // Import annotations from the XFDF file into the bound PDF
            // Correct method name is ImportAnnotationsFromXfdf
            editor.ImportAnnotationsFromXfdf(importXfdfPath);

            // Export the current annotations to a new XFDF file (round‑trip)
            // ExportAnnotationsXfdf requires a stream, page range and an array of annotation type names.
            int startPage = 1;
            int endPage = editor.Document.Pages.Count; // get total pages from the bound document
            string[] annotationTypes = null; // null means export all annotation types
            using (FileStream xfdfStream = File.Create(exportXfdfPath))
            {
                editor.ExportAnnotationsXfdf(xfdfStream, startPage, endPage, annotationTypes);
            }

            Console.WriteLine($"Annotations imported from '{importXfdfPath}' and exported to '{exportXfdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
