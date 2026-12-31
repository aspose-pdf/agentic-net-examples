// Remove Form Field from PDF using FormEditor
//
// Demonstrates how to bind a PDF document, delete a specific form field, and save the updated file
// using Aspose.Pdf's FormEditor class.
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
        const string outputPath = "output041.pdf";
        const string fieldName = "Comments";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Bind the source PDF document.
            editor.BindPdf(inputPath);

            // Remove the form field named "Comments". If the field does not exist, the call is ignored.
            editor.RemoveField(fieldName);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' removed and saved to '{outputPath}'.");
    }
}
