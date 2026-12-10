// Import Form Fields from JSON into PDF
//
// Demonstrates loading a PDF, reading a JSON file with form data (exported with WriteIndented),
// importing the data into the PDF form, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // needed for Form extensions

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath  = "template.pdf";      // PDF with form fields
        const string jsonPath      = "formData.json";    // JSON exported with WriteIndented
        const string outputPdfPath = "filled_form.pdf";  // Resulting PDF

        // Verify files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"JSON file not found: {jsonPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Read the entire JSON content (indentation does not affect parsing)
                string jsonContent = File.ReadAllText(jsonPath);

                // Import all form fields from the JSON into the document's form.
                // The correct API is ImportFromJson (not LoadFromJson).
                pdfDoc.Form.ImportFromJson(jsonContent);

                // Save the updated PDF.
                pdfDoc.Save(outputPdfPath);
            }

            Console.WriteLine($"Form fields imported and PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
