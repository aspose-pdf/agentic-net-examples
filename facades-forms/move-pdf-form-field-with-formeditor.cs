// Move PDF Form Field Using FormEditor
//
// Shows how to load a PDF, bind it to the FormEditor facade, move a form field to new coordinates,
// and save the modified document.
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
        const string inputPath  = "source.pdf";
        const string outputPath = "moved4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a FormEditor facade (does NOT implement IDisposable)
            FormEditor formEditor = new FormEditor();

            // Bind the loaded document to the FormEditor
            formEditor.BindPdf(doc);

            // Move the form field named "Phone" to the rectangle (160,210)-(260,310)
            formEditor.MoveField("Phone", 160, 210, 260, 310);

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Field moved and saved to '{outputPath}'.");
    }
}