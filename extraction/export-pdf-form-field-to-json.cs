// Export PDF Form Field Value to JSON via FileStream
//
// Demonstrates loading a PDF with Aspose.Pdf using a FileStream, reading a specific form field
// value, and writing it to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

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
        const string outputJsonPath = "field.json";
        const string targetFieldName = "myField";

        // Ensure the input PDF exists – create a minimal PDF with the required form field if it does not.
        if (!File.Exists(inputPdfPath))
        {
            using (var seed = new Document())
            {
                // Add a page.
                var page = seed.Pages.Add();

                // Define the rectangle for the text box field.
                var rect = new Aspose.Pdf.Rectangle(100, 700, 300, 730);

                // Create a text box form field on the page.
                var textBox = new TextBoxField(page, rect)
                {
                    PartialName = targetFieldName,
                    Value = "Sample Value"
                };

                // Add the field to the document's AcroForm.
                seed.Form.Add(textBox, 1);

                // Save the generated PDF.
                seed.Save(inputPdfPath);
            }
        }

        // Open the PDF via a FileStream.
        using (FileStream pdfStream = new FileStream(inputPdfPath, FileMode.Open, FileAccess.Read))
        {
            // Load the document from the stream.
            using (Document doc = new Document(pdfStream))
            {
                // Retrieve the form field (assumed to be a text box).
                TextBoxField? field = doc.Form[targetFieldName] as TextBoxField;
                string fieldValue = field?.Value ?? string.Empty;

                // Prepare JSON payload.
                var payload = new
                {
                    FieldName = targetFieldName,
                    Value = fieldValue
                };
                string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to a file using a FileStream.
                using (FileStream jsonStream = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
                using (StreamWriter writer = new StreamWriter(jsonStream))
                {
                    writer.Write(json);
                }
            }
        }

        Console.WriteLine($"Field '{targetFieldName}' value exported to '{outputJsonPath}'.");
    }
}
