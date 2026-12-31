// Move PDF Form Field to Another Page
//
// Demonstrates how to bind a PDF with Aspose.Pdf.Facades.FormEditor, move a specific form field to
// a new location on a different page, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output22.pdf";
        const string fieldName  = "DepartmentList";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to FormEditor
        FormEditor formEditor = new FormEditor();
        formEditor.BindPdf(inputPath);

        // Move the field to page 2 at the specified rectangle (llx, lly, urx, ury)
        // Coordinates: lower‑left (50,400), upper‑right (150,450)
        formEditor.MoveField(fieldName, 50f, 400f, 150f, 450f);

        // Save the modified document
        formEditor.Save(outputPath);

        // Release resources
        formEditor.Close();

        Console.WriteLine($"Field '{fieldName}' moved and saved to '{outputPath}'.");
    }
}