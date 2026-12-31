// Copy Inner PDF Form Field to Another Page
//
// Demonstrates binding a PDF to FormEditor, copying an inner form field to a different page, and
// saving the modified document.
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
        const string outputPath = "result.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable in recent versions, so we can use a using block
        using (var editor = new FormEditor())
        {
            // Bind the PDF document to the editor
            editor.BindPdf(inputPath);

            // Copy the inner definition of the field "LastName" to a new field "LastNameCopy" on page 2
            // The correct method is CopyInnerField, not CopyField.
            editor.CopyInnerField("LastName", "LastNameCopy", 2);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Field copied and saved to '{outputPath}'.");
    }
}
