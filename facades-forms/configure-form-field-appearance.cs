// Set Font Size for PDF Form Field Using FormEditor Facade
//
// Demonstrates how to bind a PDF to a FormEditor, configure the Facade font size, apply it to a
// specific form field, and save the updated document.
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
        const string outputPath = "output14.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to a FormEditor instance
        FormEditor editor = new FormEditor();
        editor.BindPdf(inputPath);

        // Set the desired appearance on the facade (applies to subsequent decorations)
        editor.Facade.FontSize = 12; // Font size in points

        // Apply the facade settings to the specific field named "CustomerName"
        editor.DecorateField("CustomerName");

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"Decorated PDF saved to '{outputPath}'.");
    }
}