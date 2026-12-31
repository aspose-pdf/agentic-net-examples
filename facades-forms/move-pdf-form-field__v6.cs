// Move PDF Form Field with FormEditor
//
// Demonstrates how to bind a PDF to the FormEditor, relocate a specific form field to new
// coordinates, and save the modified document.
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
        const string outputPath = "signedMoved.pdf";
        const string fieldName = "Signature";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable; instantiate directly.
        FormEditor formEditor = new FormEditor();
        // Bind the PDF to the editor.
        formEditor.BindPdf(inputPath);

        // Move the specified form field using the overload that takes individual coordinates.
        // Parameters: field name, lower‑left X, lower‑left Y, upper‑right X, upper‑right Y.
        formEditor.MoveField(fieldName, 300f, 400f, 500f, 600f);

        // Save the updated PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"Field '{fieldName}' moved and saved to '{outputPath}'.");
    }
}
