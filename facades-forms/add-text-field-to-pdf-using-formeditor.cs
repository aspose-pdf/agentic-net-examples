// Add Text Field to PDF Using FormEditor
//
// Demonstrates how to bind an existing PDF, insert a text form field named "CustomerName" on the
// first page, and save the result using Aspose.Pdf's FormEditor.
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
        const string outputPath = "output001.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable; ensure proper disposal
        using (FormEditor editor = new FormEditor())
        {
            // Bind the source PDF document
            editor.BindPdf(inputPath);

            // Add a text field named "CustomerName" on page 1
            // Rectangle defined by lower‑left (100,200) and upper‑right (300,220)
            editor.AddField(FieldType.Text, "CustomerName", 1, 100, 200, 300, 220);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
