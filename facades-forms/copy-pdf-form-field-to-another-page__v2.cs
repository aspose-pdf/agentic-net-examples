// Copy PDF Form Field to Another Page
//
// Loads a PDF, reads the value of the 'Phone' form field, creates a new TextBoxField named
// 'PhoneCopy' on page 4 with the same value, and saves the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            Document doc = new Document(inputPath);

            // Retrieve the value of the existing field named "Phone"
            string phoneValue = string.Empty;
            if (doc.Form.HasField("Phone"))
            {
                // The field returned by the indexer is a WidgetAnnotation; cast to TextBoxField when appropriate
                var phoneField = doc.Form["Phone"] as TextBoxField;
                if (phoneField != null)
                {
                    phoneValue = phoneField.Value?.ToString() ?? string.Empty;
                }
            }

            // Define the rectangle for the new field on page 4 (coordinates are in points)
            double llx = 100; // lower‑left X
            double lly = 500; // lower‑left Y
            double urx = 200; // upper‑right X
            double ury = 520; // upper‑right Y
            Rectangle rect = new Rectangle(llx, lly, urx, ury);

            // Create a new TextBoxField named "PhoneCopy" with the same value
            TextBoxField copyField = new TextBoxField(doc.Pages[4], rect)
            {
                PartialName = "PhoneCopy",
                Value = phoneValue
            };

            // Add the new field to the form on page 4 (page numbers are 1‑based)
            doc.Form.Add(copyField, 4);

            // Save the modified PDF
            doc.Save(outputPath);

            Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
