// Copy Outer Form Field from Template to PDF Page
//
// Shows how to bind a source PDF, copy an outer form field from a template PDF onto a specific
// page, and save the modified document using Aspose.Pdf.Facades.FormEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdf   = "source.pdf";
        const string templatePdf = "template.pdf";
        const string outputPdf   = "approved.pdf";
        const string fieldName   = "Approval";
        const int    targetPage  = 3;

        // Verify input files exist
        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePdf}");
            return;
        }
        if (!File.Exists(templatePdf))
        {
            Console.Error.WriteLine($"Template file not found: {templatePdf}");
            return;
        }

        // FormEditor works directly with PDF files; no Document object is needed.
        using (FormEditor formEditor = new FormEditor())
        {
            // Bind the source PDF to the editor.
            formEditor.BindPdf(sourcePdf);

            // Copy the outer field named "Approval" from the template PDF onto page 3 of the source PDF.
            // The correct method is CopyOuterField (there is no CopyField).
            formEditor.CopyOuterField(templatePdf, fieldName, targetPage);

            // Save the modified PDF.
            formEditor.Save(outputPdf);
        }

        Console.WriteLine($"Field '{fieldName}' copied to page {targetPage} and saved as '{outputPdf}'.");
    }
}
