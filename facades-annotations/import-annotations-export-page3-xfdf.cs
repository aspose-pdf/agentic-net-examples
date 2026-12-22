// Import and Export PDF Annotations via XFDF on a Specific Page
//
// Shows how to bind a PDF with PdfAnnotationEditor, import annotations from an XFDF file, and
// export annotations from a chosen page to a new XFDF file.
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
        const string pdfPath = "schedule_update.pdf";
        const string importXfdf = "scheduleAdditions.xfdf";
        const string exportXfdf = "page3Export.xfdf";
        const int pageNumber = 3;

        // Verify required files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(importXfdf))
        {
            Console.Error.WriteLine($"XFDF to import not found: {importXfdf}");
            return;
        }

        // Create the annotation editor (does not implement IDisposable)
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the PDF document to the editor
        editor.BindPdf(pdfPath);

        // Import annotations from the XFDF file – use the dedicated method for XFDF
        editor.ImportAnnotationsFromXfdf(importXfdf);

        // Export annotations from the specified page to a new XFDF file.
        // Use the overload that accepts a string[] of annotation type names.
        // An empty string array means "export all annotation types".
        using (FileStream fs = File.Create(exportXfdf))
        {
            editor.ExportAnnotationsXfdf(fs, pageNumber, pageNumber, new string[0]);
        }

        // Close the editor (optional but good practice)
        editor.Close();

        Console.WriteLine($"Annotations from page {pageNumber} exported to {exportXfdf}");
    }
}
