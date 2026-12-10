// Extract Unsigned Content Information from PDF
//
// Loads a PDF, collects all page numbers and form field names as a proxy for unsigned content, and
// saves the details to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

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
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "unsigned_content.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Approximate unsigned content by returning all page numbers and all form field names.
            var unsignedInfo = new
            {
                // All page numbers (1‑based) in the document.
                Pages = Enumerable.Range(1, doc.Pages.Count).ToArray(),

                // Names of all form fields present in the document.
                Forms = doc.Form?.Fields?
                    .Select(f => f.PartialName ?? f.Name ?? f.FullName ?? string.Empty)
                    .Where(name => !string.IsNullOrEmpty(name))
                    .ToArray() ?? Array.Empty<string>()
            };

            // Serialize the information to JSON with indentation for readability.
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(unsignedInfo, jsonOptions);

            // Write the JSON to the output file.
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"Unsigned content details saved to '{outputJsonPath}'.");
    }
}
