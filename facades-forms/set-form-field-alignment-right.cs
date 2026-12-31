// Set PDF Form Field Alignment to Right
//
// Demonstrates how to load a PDF, bind it to a FormEditor, change the alignment of a form field
// named "AddressLine" to right-aligned, and save the modified document.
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
        const string outputPath = "output25.pdf";
        const string fieldName = "AddressLine";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor formEditor = new FormEditor())
        {
            // Bind the PDF document to the editor.
            formEditor.BindPdf(inputPath);

            // SetFieldAlignment expects an int, not the enum directly.
            // Cast the Aspose.Pdf.HorizontalAlignment value to int.
            formEditor.SetFieldAlignment(fieldName, (int)HorizontalAlignment.Right);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
