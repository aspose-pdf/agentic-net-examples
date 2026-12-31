// Set Character Limit for PDF Form Field
//
// Shows how to load a PDF form, apply a character limit to a specific text field using
// Aspose.Pdf.Facades.FormEditor, and save the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "feedback_form_v4.pdf";
        const string outputPath = "summary_limited.pdf";
        const string fieldName  = "Summary";
        const int    charLimit  = 30;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create FormEditor instance (Facades API)
        FormEditor formEditor = new FormEditor();

        // Load the PDF document into the editor
        formEditor.BindPdf(inputPath);

        // Apply a character limit of 30 to the "Summary" field
        formEditor.SetFieldLimit(fieldName, charLimit);

        // Save the updated PDF
        formEditor.Save(outputPath);

        Console.WriteLine($"Field '{fieldName}' limited to {charLimit} characters. Saved as '{outputPath}'.");
    }
}