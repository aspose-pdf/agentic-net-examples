// Move PDF Form Field Using FormEditor
//
// Shows how to bind a PDF to Aspose.Pdf.Facades.FormEditor, move a specific form field to new
// coordinates, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "moved3.pdf";
        const string fieldName = "Email";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so a using block is not required.
        FormEditor formEditor = new FormEditor();

        // Bind the PDF document to the editor.
        formEditor.BindPdf(inputPath);

        // Move the form field to the specified rectangle (llx, lly, urx, ury).
        formEditor.MoveField(fieldName, 140, 190, 240, 290);

        // Save the modified PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"Field '{fieldName}' moved and saved to '{outputPath}'.");
    }
}