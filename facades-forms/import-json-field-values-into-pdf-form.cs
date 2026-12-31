// Import Form Field Values from JSON using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF document, import form field values from a JSON file, and save the
// updated PDF using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "JsonTarget.pdf";
        const string jsonPath = "FieldsInput.json";
        const string outputPath = "JsonUpdated.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"JSON not found: {jsonPath}");
            return;
        }

        try
        {
            // Explicitly use the Facades.Form class to avoid any ambiguity with Aspose.Pdf.Forms.Form
            using (Aspose.Pdf.Facades.Form form = new Aspose.Pdf.Facades.Form())
            {
                // Bind the source PDF
                form.BindPdf(pdfPath);

                // Import field values from the JSON file – ImportJson expects a Stream, not a file path
                using (FileStream jsonStream = File.OpenRead(jsonPath))
                {
                    form.ImportJson(jsonStream);
                }

                // Save the updated PDF
                form.Save(outputPath);
            }

            Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
