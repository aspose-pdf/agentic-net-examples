// Add Text Field to PDF Using FormEditor
//
// Demonstrates how to bind an existing PDF, add a single‑line text form field named "CustomerName"
// on page 1, and save the modified document using Aspose.Pdf's FormEditor facade.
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
        const string outputPath = "output1.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use FormEditor to add a text field. The correct API is AddField(FieldType, name, page, llx, lly, urx, ury).
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Rectangle coordinates: lower‑left x, lower‑left y, upper‑right x, upper‑right y
            // Add a single‑line text field named "CustomerName" on page 1.
            editor.AddField(FieldType.Text, "CustomerName", 1, 100, 150, 200, 170);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Saved output PDF to '{outputPath}'.");
    }
}
