// Set PDF Form Field to Read‑Only Using FormEditor
//
// Loads a PDF, binds it with FormEditor, marks the "Date" form field as read‑only, and saves the
// modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "questionnaire_form.pdf";
        const string outputPath = "readonly_date.pdf";

        // Ensure the source PDF exists
        if (!System.IO.File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a FormEditor instance (Facades API)
        using (FormEditor formEditor = new FormEditor())
        {
            // Bind the PDF document to the editor
            formEditor.BindPdf(inputPath);

            // Set the ReadOnly attribute on the field named "Date"
            // FormEditor does not have SetFieldProperty; the correct method is SetFieldAttribute.
            formEditor.SetFieldAttribute("Date", PropertyFlag.ReadOnly);

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with read‑only Date field: {outputPath}");
    }
}
