// Export SubmitFormAction URLs from PDF Form Buttons
//
// Loads a PDF, scans its form fields for button fields that have an OnActivated SubmitFormAction,
// and writes the field names with their target URLs to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // SubmitFormAction lives here
using Aspose.Pdf.Forms;

class ExportSubmitFormUrls
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "submit_actions.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare a list to hold field name and URL pairs
            var submitActions = new List<object>();

            // Iterate over all form fields (if any)
            foreach (var field in doc.Form?.Fields ?? Enumerable.Empty<Field>())
            {
                // Only ButtonField (and its subclasses) expose the OnActivated property.
                if (field is ButtonField button && button.OnActivated is SubmitFormAction submitAction)
                {
                    submitActions.Add(new
                    {
                        FieldName = button.FullName,
                        Url = submitAction.Url
                    });
                }
            }

            // Serialize the collected data to pretty‑printed JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(submitActions, jsonOptions);

            // Write the JSON to the output file
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"Export completed. JSON saved to '{outputJsonPath}'.");
    }
}
