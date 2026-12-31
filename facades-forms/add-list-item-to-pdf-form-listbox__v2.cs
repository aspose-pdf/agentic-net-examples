// Add List Item to PDF Form ListBox
//
// Shows how to bind a PDF to the FormEditor facade, add a new list item to a ListBox form field,
// and save the modified PDF.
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
        const string inputPath  = "survey_results.pdf";
        const string outputPath = "updated_results.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the FormEditor facade
        FormEditor formEditor = new FormEditor();
        formEditor.BindPdf(inputPath);

        // Add a new list item "Neutral" to the ListBox field named "Satisfaction"
        formEditor.AddListItem("Satisfaction", "Neutral");

        // Save the modified PDF
        formEditor.Save(outputPath);

        // Dispose the facade if it implements IDisposable
        if (formEditor is IDisposable disposable)
            disposable.Dispose();

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}