// Export Widget Annotation Field to JSON
//
// Loads a PDF, locates a specific form field (WidgetAnnotation) by name, and writes its key
// properties to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "widget.json";
        const string widgetName = "myWidget"; // name of the form field to export

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(pdfPath))
            {
                // Locate the form field (WidgetAnnotation) by its partial name
                Field targetField = doc.Form.Fields
                                         .FirstOrDefault(f => string.Equals(f.PartialName, widgetName, StringComparison.Ordinal));

                if (targetField == null)
                {
                    Console.Error.WriteLine($"Form field named '{widgetName}' not found.");
                    return;
                }

                // Build a DTO for JSON serialization. Only properties that actually exist on Field are used.
                var fieldInfo = new
                {
                    FieldName = targetField.PartialName,
                    Rect = new
                    {
                        targetField.Rect.LLX,
                        targetField.Rect.LLY,
                        targetField.Rect.URX,
                        targetField.Rect.URY
                    },
                    // Flags is an enum; serialize its integer value for readability
                    Flags = (int)targetField.Flags,
                    // AppearanceState is not exposed directly on Field; include a placeholder if needed
                    AppearanceState = (string)null
                };

                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(fieldInfo, options);
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"Form field exported to '{jsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
