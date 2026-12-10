// Export and Import PDF Form Data Using JSON
//
// Demonstrates loading a PDF with an AcroForm, exporting its field values to a JSON file, importing
// modified JSON back into the form, and saving the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath      = "input.pdf";
        const string exportedJsonPath  = "fields.json";
        const string modifiedJsonPath  = "fields_updated.json";
        const string outputPdfPath     = "json_updated.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF (which contains an AcroForm)
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // ------------------------------------------------------------
            // Export current form field values to a JSON file (core API).
            // ------------------------------------------------------------
            using (FileStream exportStream = new FileStream(exportedJsonPath, FileMode.Create, FileAccess.Write))
            {
                pdfDoc.Form.ExportToJson(exportStream);
            }
            Console.WriteLine($"Form data exported to: {exportedJsonPath}");

            // -----------------------------------------------------------------
            // At this point the JSON can be edited externally.
            // For demonstration we simply copy the original JSON to the
            // "modified" file if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(modifiedJsonPath))
            {
                File.Copy(exportedJsonPath, modifiedJsonPath, true);
            }

            // ------------------------------------------------------------
            // Import the (potentially) modified JSON back into the PDF form
            // ------------------------------------------------------------
            using (FileStream importStream = new FileStream(modifiedJsonPath, FileMode.Open, FileAccess.Read))
            {
                pdfDoc.Form.ImportFromJson(importStream);
            }
            Console.WriteLine($"Modified form data imported from: {modifiedJsonPath}");

            // Save the updated PDF; default Save() writes PDF format
            pdfDoc.Save(outputPdfPath);
            Console.WriteLine($"Updated PDF saved as: {outputPdfPath}");
        }
    }
}
