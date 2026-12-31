// Set Email Field as Required in PDF Form
//
// Loads a PDF form, marks the "Email" field as required using the FormEditor facade, and saves the
// updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // for PropertyFlag

class Program
{
    static void Main()
    {
        const string inputPath  = "survey_form.pdf";
        const string outputPath = "required_email.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the FormEditor facade
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF into the editor
            formEditor.BindPdf(inputPath);

            // Mark the "Email" field as required using SetFieldAttribute
            formEditor.SetFieldAttribute("Email", PropertyFlag.Required);

            // Save the updated PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with required Email field: {outputPath}");
    }
}
