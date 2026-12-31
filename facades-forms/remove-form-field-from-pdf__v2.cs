// Remove PDF Form Field Using FormEditor
//
// Demonstrates how to delete a specific form field from a PDF document with Aspose.Pdf's FormEditor
// and save the result.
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
        const string outputPath = "output.pdf";
        const string fieldName  = "radioOption";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so use a using block for deterministic disposal
        using (FormEditor editor = new FormEditor())
        {
            // Load the PDF document into the editor
            editor.BindPdf(inputPath);

            // Remove the form field named "radioOption"
            editor.RemoveField(fieldName);

            // Save the modified PDF to a new file
            editor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' removed and saved to '{outputPath}'.");
    }
}