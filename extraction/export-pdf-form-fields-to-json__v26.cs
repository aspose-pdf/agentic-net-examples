// Export PDF Form Fields to JSON Using MemoryStream
//
// Demonstrates loading a PDF with Aspose.Pdf, exporting all form fields to JSON via a MemoryStream,
// and saving the stream directly to a .json file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "form_fields.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Export all form fields directly to a MemoryStream
                using (MemoryStream ms = new MemoryStream())
                {
                    // The ExportToJson method requires a destination stream (or file path).
                    // Passing the MemoryStream writes the JSON content into it.
                    doc.Form.ExportToJson(ms);

                    // Reset the stream position before reading/copying.
                    ms.Position = 0;

                    // Save the MemoryStream directly to a .json file.
                    using (FileStream file = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
                    {
                        ms.CopyTo(file);
                    }
                }
            }

            Console.WriteLine($"Form fields exported to '{outputJsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
