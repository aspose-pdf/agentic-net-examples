// Extract TextBox Max Length and Save as Metadata
//
// Loads a PDF, reads the MaxLen property of a TextBox form field named "summary", writes the value
// to a JSON metadata file, and saves the unchanged PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string metadataPath = "metadata.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Attempt to locate a form field named "summary"
            TextBoxField? summaryField = pdfDoc.Form["summary"] as TextBoxField;
            if (summaryField == null)
            {
                Console.Error.WriteLine("Form field 'summary' not found or is not a text box.");
                return;
            }

            // Read the maximum character limit (MaxLen) of the field
            int maxLen = summaryField.MaxLen;

            // Prepare metadata object
            var metadata = new
            {
                SummaryMaxLength = maxLen
            };

            // Serialize metadata to JSON and write to file
            string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(metadataPath, json);
            Console.WriteLine($"Metadata written to {metadataPath}: {json}");

            // Save the (unchanged) PDF to a new file
            pdfDoc.Save(outputPdfPath);
            Console.WriteLine($"PDF saved to {outputPdfPath}");
        }
    }
}