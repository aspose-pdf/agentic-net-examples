// Set Maximum Character Limit for a PDF Form Field
//
// Shows how to load a PDF, bind it to FormEditor, set a character limit on a specific form field,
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName  = "feedback";   // name of the form field to limit
        const int    maxLength  = 100;          // maximum characters allowed

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // FormEditor works with the PDF document via BindPdf
            FormEditor formEditor = new FormEditor();
            formEditor.BindPdf(doc);

            // Set the maximum character limit for the specified field
            formEditor.SetFieldLimit(fieldName, maxLength);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' limited to {maxLength} characters. Saved to '{outputPath}'.");
    }
}