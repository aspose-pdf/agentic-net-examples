// Add Required Text Field to PDF Form
//
// Shows how to load an existing PDF, insert a required text field named "EffectiveDate" on page
// one, and save the modified document using Aspose.Pdf Facades.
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
        const string inputPath  = "contract_form_v5.pdf";
        const string outputPath = "required_date.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor is a Facades class used to manipulate form fields.
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the existing PDF.
            formEditor.BindPdf(inputPath);

            // Add a required text field named "EffectiveDate" on page 1.
            // Parameters: field type, partial name, page number (1‑based),
            // lower‑left X, lower‑left Y, upper‑right X, upper‑right Y.
            // Adjust the rectangle values to suit the actual layout.
            formEditor.AddField(FieldType.Text, "EffectiveDate", 1, 100, 500, 200, 520);

            // Mark the field as required. The FormEditor API uses SetFieldAttribute
            // with the PropertyFlag enum for this purpose.
            formEditor.SetFieldAttribute("EffectiveDate", PropertyFlag.Required);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Form field added and saved to '{outputPath}'.");
    }
}
