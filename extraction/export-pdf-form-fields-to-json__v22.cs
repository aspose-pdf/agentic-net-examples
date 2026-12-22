// Export PDF Form Fields to JSON using MemoryStream
//
// Loads a PDF, checks for interactive form fields, exports the fields to a JSON representation via
// a MemoryStream, and writes the JSON to a file on disk.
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
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Check if the document contains any form fields
            if (doc.Form == null || doc.Form.Count == 0)
            {
                Console.WriteLine("No form fields found in the PDF.");
                return;
            }

            // Export form fields to JSON using a MemoryStream
            using (MemoryStream jsonStream = new MemoryStream())
            {
                // ExportToJson writes the JSON representation of the form into the stream
                doc.Form.ExportToJson(jsonStream);

                // Reset stream position before reading/writing
                jsonStream.Position = 0;

                // Write the JSON content from the MemoryStream to a file on disk
                using (FileStream file = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
                {
                    jsonStream.CopyTo(file);
                }
            }
        }

        Console.WriteLine($"Form fields exported to '{outputJsonPath}'.");
    }
}