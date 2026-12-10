// Create PDF and Import Form Fields from JSON
//
// Shows how to generate an empty PDF, add a page, and import AcroForm fields from a JSON file using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // needed for Form extension methods

class Program
{
    static void Main()
    {
        // Path to the JSON file containing form field definitions
        const string jsonPath = "formFields.json";

        // Output PDF file path
        const string outputPdf = "output.pdf";

        // Verify that the JSON file exists
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"JSON file not found: {jsonPath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single empty page (Aspose.Pdf uses 1‑based indexing)
            doc.Pages.Add();

            // Import all form fields from the JSON file into the document's AcroForm
            // The correct API is ImportFromJson – there is no ImportFieldsFromJson.
            doc.Form.ImportFromJson(jsonPath);

            // Save the resulting PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF created with imported form fields: {outputPdf}");
    }
}
