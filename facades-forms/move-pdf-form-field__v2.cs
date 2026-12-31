// Move PDF Form Field Using FormEditor
//
// Shows how to bind a PDF to Aspose.Pdf.Facades.FormEditor, move a specific form field to new
// coordinates, and save the updated document.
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
        const string inputPath = "source.pdf";
        const string outputPath = "moved1.pdf";
        const string fieldName = "FirstName";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF to FormEditor, move the field, and save the result.
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);
            // Move the field to the rectangle defined by lower‑left (100,150) and upper‑right (200,250)
            formEditor.MoveField(fieldName, 100, 150, 200, 250);
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' moved and saved to '{outputPath}'.");
    }
}