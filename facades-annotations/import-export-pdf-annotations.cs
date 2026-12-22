// Import and Export PDF Annotations via XFDF
//
// Shows how to bind a PDF with PdfAnnotationEditor, import annotations from an XFDF file, and
// export annotations from a specific page range to a new XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "schedule_v1.pdf";
        const string importXfdf = "scheduleAnnotations.xfdf";
        const string exportXfdf = "scheduleExport.xfdf";
        const int startPage = 3;
        const int endPage = 8;

        // Verify required files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }
        if (!File.Exists(importXfdf))
        {
            Console.Error.WriteLine($"XFDF file to import not found: {importXfdf}");
            return;
        }

        try
        {
            // PdfAnnotationEditor does not implement IDisposable, so no using block is needed
            var editor = new PdfAnnotationEditor();

            // Bind the PDF document to the editor
            editor.BindPdf(pdfPath);

            // Import annotations from the XFDF file (use the dedicated method for XFDF)
            editor.ImportAnnotationsFromXfdf(importXfdf);

            // Export annotations from pages 3 through 8 to a new XFDF file
            using (FileStream outStream = File.Create(exportXfdf))
            {
                // Cast null to string[] to select the overload that accepts string[]
                editor.ExportAnnotationsXfdf(outStream, startPage, endPage, (string[])null);
            }

            // Close the editor (optional but good practice)
            editor.Close();

            Console.WriteLine($"Annotations exported to '{exportXfdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
