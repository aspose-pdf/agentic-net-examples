// Import JSON Field Value into PDF Form Field
//
// Loads a PDF, reads a field value from a JSON MemoryStream, and sets the value of a specified
// AcroForm text box field before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Ensure the source PDF exists; create a simple one with a text box if missing.
        if (!File.Exists(inputPath))
        {
            using (Document tempDoc = new Document())
            {
                // Add a blank page.
                Page page = tempDoc.Pages.Add();

                // Create a text box form field named "myField".
                TextBoxField textBox = new TextBoxField(page, new Rectangle(100, 600, 300, 620))
                {
                    PartialName = "myField",
                    Value = "" // initial empty value
                };
                tempDoc.Form.Add(textBox, 1);

                tempDoc.Save(inputPath);
                Console.WriteLine($"Created placeholder PDF with field 'myField' at '{inputPath}'.");
            }
        }

        // JSON containing the field value. In a real scenario this would come from elsewhere.
        string json = "{\"myField\":\"Hello World from JSON\"}";
        using (MemoryStream jsonStream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
        {
            // Parse the JSON to extract the value for the target field.
            using (JsonDocument jsonDoc = JsonDocument.Parse(jsonStream))
            {
                JsonElement root = jsonDoc.RootElement;

                // Specify the source field name.
                string fieldName = "myField";

                if (!root.TryGetProperty(fieldName, out JsonElement fieldValueElement))
                {
                    Console.Error.WriteLine($"Field '{fieldName}' not found in JSON.");
                    return;
                }

                string fieldValue = fieldValueElement.GetString() ?? string.Empty;

                // Load the PDF and set the form field value.
                using (Document pdfDoc = new Document(inputPath))
                {
                    // Access the AcroForm.
                    Form pdfForm = pdfDoc.Form;

                    // Retrieve the field by its partial name.
                    if (pdfForm[fieldName] is TextBoxField textBoxField)
                    {
                        textBoxField.Value = fieldValue;
                        Console.WriteLine($"Set field '{fieldName}' to '{fieldValue}'.");
                    }
                    else
                    {
                        Console.Error.WriteLine($"Form field '{fieldName}' not found or is not a TextBoxField.");
                        return;
                    }

                    // Save the modified PDF.
                    pdfDoc.Save(outputPath);
                    Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
                }
            }
        }
    }
}