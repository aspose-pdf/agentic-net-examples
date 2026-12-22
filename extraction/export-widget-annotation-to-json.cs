// Export Widget Annotation Field to JSON
//
// Loads a PDF, locates a specific widget annotation (form field) by its name, and writes the
// field's properties to a JSON file using a FileStream.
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
        const string outputJsonPath = "widgetAnnotation.json";
        const string targetFieldName = "MyWidgetField"; // change to the desired field name

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load PDF via FileStream inside a using block (document-disposal-with-using rule)
        using (FileStream pdfStream = File.OpenRead(inputPdfPath))
        using (Document doc = new Document(pdfStream))
        {
            // Iterate over form fields (iterate-form-fields-using-field-type rule)
            Field foundField = null;
            foreach (Field field in doc.Form.Fields)
            {
                // Field.PartialName holds the widget name used in the PDF form
                if (string.Equals(field.PartialName, targetFieldName, StringComparison.Ordinal))
                {
                    foundField = field;
                    break;
                }
            }

            if (foundField == null)
            {
                Console.Error.WriteLine($"Form field with name '{targetFieldName}' not found.");
                return;
            }

            // Prepare a simple DTO for JSON serialization
            var fieldDto = new
            {
                Name = foundField.PartialName,
                Rectangle = new
                {
                    LowerLeftX = foundField.Rect?.LLX ?? 0,
                    LowerLeftY = foundField.Rect?.LLY ?? 0,
                    UpperRightX = foundField.Rect?.URX ?? 0,
                    UpperRightY = foundField.Rect?.URY ?? 0
                },
                PageIndex = foundField.PageIndex,
                Flags = (int)foundField.Flags,
                Value = foundField.Value?.ToString()
            };

            // Serialize to JSON and write via FileStream
            using (FileStream jsonStream = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                JsonSerializer.Serialize(jsonStream, fieldDto, options);
            }

            Console.WriteLine($"Form field exported to JSON: {outputJsonPath}");
        }
    }
}
