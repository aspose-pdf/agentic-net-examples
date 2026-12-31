// Add Submit Button to PDF Using FormEditor
//
// Shows how to bind an existing PDF, add a push‑button field on page 3 at specific coordinates, and
// save the modified document using Aspose.Pdf.Facades.FormEditor.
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
        const string outputPath = "output003.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable; ensure deterministic disposal
        using (FormEditor formEditor = new FormEditor())
        {
            // Bind the source PDF document
            formEditor.BindPdf(inputPath);

            // Add a push‑button field named "SubmitOrder" on page 3.
            // Rectangle coordinates: lower‑left (200,300) – upper‑right (300,350)
            formEditor.AddField(FieldType.PushButton, "SubmitOrder", 3, 200, 300, 300, 350);

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Button field added and saved to '{outputPath}'.");
    }
}
