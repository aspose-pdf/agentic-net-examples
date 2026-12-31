// Add Required Text Field to PDF Form
//
// Shows how to bind an existing PDF, add a required text field on page one, and save the modified
// document using Aspose.Pdf's FormEditor.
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
        const string inputPath  = "application_form_v4.pdf";
        const string outputPath = "required_project.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we instantiate it directly.
        FormEditor formEditor = new FormEditor();

        // Bind the existing PDF file.
        formEditor.BindPdf(inputPath);

        // Define the rectangle where the text field will be placed (llx, lly, urx, ury).
        // Adjust coordinates as needed for your specific form layout.
        float llx = 100f;
        float lly = 700f;
        float urx = 300f;
        float ury = 730f;

        // Add a text field named "ProjectName" on page 1.
        // The correct method is AddField(FieldType, name, page, llx, lly, urx, ury).
        formEditor.AddField(FieldType.Text, "ProjectName", 1, llx, lly, urx, ury);

        // Mark the newly added field as required.
        // Use SetFieldAttribute with PropertyFlag.Required.
        formEditor.SetFieldAttribute("ProjectName", PropertyFlag.Required);

        // Save the modified PDF.
        formEditor.Save(outputPath);

        // Optionally close the editor (not strictly required but good practice).
        formEditor.Close();

        Console.WriteLine($"Required text field added and saved to '{outputPath}'.");
    }
}
