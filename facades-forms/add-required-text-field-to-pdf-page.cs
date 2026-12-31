// Add Required Text Field to PDF Using FormEditor
//
// Shows how to bind a PDF with the FormEditor facade, add a required text field on page three, and
// save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "application.pdf";
        const string outputPath = "result.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create FormEditor facade and bind it to the source PDF
            using (FormEditor editor = new FormEditor())
            {
                editor.BindPdf(inputPath);

                // Define the rectangle for the text field on page 3 (llx, lly, urx, ury)
                float llx = 100f;
                float lly = 500f;
                float urx = 300f;
                float ury = 520f;

                // Add a text field named "ApplicantName" on page 3
                editor.AddField(FieldType.Text, "ApplicantName", 3, llx, lly, urx, ury);

                // Mark the field as required
                editor.SetFieldAttribute("ApplicantName", PropertyFlag.Required);

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"Form field added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
