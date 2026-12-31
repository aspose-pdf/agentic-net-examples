// Remove PDF Form Field Using FormEditor
//
// Demonstrates how to load a PDF, delete a specific form field named "captchaResponse" with
// Aspose.Pdf's FormEditor, and save the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName  = "captchaResponse";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, remove the specified form field, and save the result.
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);          // Load the PDF into the FormEditor.
            editor.RemoveField(fieldName);      // Remove the field named "captchaResponse".
            editor.Save(outputPath);            // Save the modified PDF.
        }

        Console.WriteLine($"Field '{fieldName}' removed and saved to '{outputPath}'.");
    }
}