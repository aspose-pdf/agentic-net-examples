// Remove a Form Field from PDF using FormEditor
//
// Demonstrates how to load a PDF, bind it to the FormEditor facade, delete a specific form field,
// and save the cleaned document.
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
        const string outputPath = "cleaned.pdf";
        const string fieldName = "ObsoleteField";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use FormEditor (the correct facade) and dispose it properly
        using (var formEditor = new FormEditor())
        {
            // Bind the source PDF
            formEditor.BindPdf(inputPath);

            // Remove the specified form field – the correct method is RemoveField
            formEditor.RemoveField(fieldName);

            // Save the cleaned PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' removed and saved to '{outputPath}'.");
    }
}
