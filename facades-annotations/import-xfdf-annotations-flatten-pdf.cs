// Import XFDF Annotations and Flatten PDF
//
// Shows how to load a PDF, import annotations from an XFDF file using PdfAnnotationEditor, flatten
// those annotations into the page content, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfAnnotationEditor resides here

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";          // source PDF
        const string xfdfPath = "annotations.xfdf"; // XFDF file containing annotations
        const string outputPath = "flattened_output.pdf";

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF not found: {xfdfPath}");
            return;
        }

        // PdfAnnotationEditor provides annotation‑related operations.
        // It does not implement IDisposable, so we use a plain instance.
        var editor = new PdfAnnotationEditor();

        // Load the PDF document
        editor.BindPdf(pdfPath);

        // Import annotations from the XFDF file (single‑file overload)
        editor.ImportAnnotationsFromXfdf(xfdfPath);

        // Flatten all annotations so they become part of the page content
        editor.FlatteningAnnotations();

        // Save the modified PDF
        editor.Save(outputPath);
        // Optional: release resources explicitly
        editor.Close();

        Console.WriteLine($"Annotations imported and flattened. Saved to '{outputPath}'.");
    }
}
