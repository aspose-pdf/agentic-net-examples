// Fill XFA PDF Form Using JSON Data
//
// Demonstrates loading an XFA‑based PDF, reading field values from a JSON file, populating the XFA
// form fields, and saving the result as a new PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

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
        const string jsonPath = "data.json";
        const string outputPdfPath = "xfa_filled_json.pdf";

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
            // Read JSON data that contains field values
            string jsonData = File.ReadAllText(jsonPath);

            // Load the PDF containing an XFA form
            using (Document doc = new Document(inputPdfPath))
            {
                // Ensure the document actually contains an XFA form
                if (!doc.Form.HasXfa)
                {
                    Console.Error.WriteLine("The PDF does not contain an XFA form.");
                    return;
                }

                // Access the XFA form object
                XFA xfa = doc.Form.XFA;

                // Parse the JSON and fill XFA fields via the indexer
                using (JsonDocument jDoc = JsonDocument.Parse(jsonData))
                {
                    foreach (JsonProperty prop in jDoc.RootElement.EnumerateObject())
                    {
                        // XFA indexer expects a string value; convert JSON value to string
                        string value = prop.Value.GetString();
                        // If the value is not a string (e.g., number, bool), fallback to its raw text representation
                        if (value == null)
                            value = prop.Value.ToString();

                        xfa[prop.Name] = value;
                    }
                }

                // Save the filled PDF
                doc.Save(outputPdfPath);
            }

            Console.WriteLine($"Filled XFA PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
