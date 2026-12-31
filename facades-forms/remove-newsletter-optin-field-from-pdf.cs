// Remove PDF Form Field Using FormEditor
//
// Demonstrates how to delete a specific form field from a PDF document using Aspose.Pdf's
// FormEditor facade and save the updated file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName = "newsletterOptIn";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor is a Facade for form manipulation.
        using (FormEditor editor = new FormEditor())
        {
            // Load the PDF document.
            editor.BindPdf(inputPath);

            // Remove the specified form field.
            editor.RemoveField(fieldName);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' removed. Saved to '{outputPath}'.");
    }
}