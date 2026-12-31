// Set Text Box Character Limit in PDF Form
//
// Demonstrates how to load a PDF, set a maximum character limit for a text box form field using
// FormEditor.SetFieldLimit, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName = "textbox1";
        const int maxChars = 15;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor operates directly on PDF files.
        FormEditor formEditor = new FormEditor();

        // Load the PDF.
        formEditor.BindPdf(inputPath);

        // Set the maximum character limit for the text box field.
        formEditor.SetFieldLimit(fieldName, maxChars);

        // Save the updated PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"PDF saved with field limit to '{outputPath}'.");
    }
}