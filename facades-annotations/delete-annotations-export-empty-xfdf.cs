// Delete All Annotations and Export Empty XFDF
//
// Demonstrates how to bind a PDF with PdfAnnotationEditor, remove all its annotations, and export
// the resulting empty annotation set to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "schedule.pdf";
        const string xfdfPath = "empty.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF, delete all annotations, and export the empty set to XFDF
            using (var editor = new PdfAnnotationEditor())
            {
                editor.BindPdf(pdfPath);
                editor.DeleteAnnotations();

                // Export the (now empty) annotation collection to XFDF
                using (var xfdfStream = File.Create(xfdfPath))
                {
                    editor.ExportAnnotationsToXfdf(xfdfStream);
                }
            }

            Console.WriteLine($"Empty XFDF exported to '{xfdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
