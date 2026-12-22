// Export WidgetAnnotation to JSON using MemoryStream
//
// Loads a PDF, locates a specific WidgetAnnotation by name, extracts its properties and field
// value, serializes the data to JSON, and writes it into a MemoryStream.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string targetFieldName = "MyWidgetField"; // name of the WidgetAnnotation to export

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Locate the desired WidgetAnnotation by its Name property and keep its page reference
            WidgetAnnotation widget = null;
            Page widgetPage = null;
            foreach (Page page in pdfDoc.Pages)
            {
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is WidgetAnnotation wa && wa.Name == targetFieldName)
                    {
                        widget = wa;
                        widgetPage = page;
                        break;
                    }
                }
                if (widget != null) break;
            }

            if (widget == null || widgetPage == null)
            {
                Console.Error.WriteLine($"WidgetAnnotation with name '{targetFieldName}' not found.");
                return;
            }

            // Retrieve the corresponding form field to get its value (if any)
            // The Form indexer returns a WidgetAnnotation, so we must cast it to Field.
            Field? formField = pdfDoc.Form[targetFieldName] as Field;
            string? fieldValue = formField?.Value?.ToString();

            // Prepare a simple DTO with the properties we want to export
            var widgetInfo = new
            {
                widget.Name,
                Rect = new
                {
                    widget.Rect.LLX,
                    widget.Rect.LLY,
                    widget.Rect.URX,
                    widget.Rect.URY
                },
                widget.Flags,
                PageNumber = widgetPage.Number,
                AnnotationType = widget.AnnotationType.ToString(),
                FieldValue = fieldValue
            };

            // Serialize the DTO to JSON
            string jsonString = JsonSerializer.Serialize(widgetInfo, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to a MemoryStream
            using (MemoryStream ms = new MemoryStream())
            {
                // Convert the JSON string to bytes (UTF-8) and write to the stream
                byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonString);
                ms.Write(jsonBytes, 0, jsonBytes.Length);

                // Reset position to the beginning if the stream needs to be read later
                ms.Position = 0;

                // For demonstration, output the JSON string to console
                Console.WriteLine("Exported WidgetAnnotation JSON:");
                Console.WriteLine(jsonString);
            }
        }
    }
}
