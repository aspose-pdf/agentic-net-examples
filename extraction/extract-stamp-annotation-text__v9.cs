// Extract Stamp Annotation Text from PDF Page
//
// Loads a PDF, locates the first StampAnnotation on page three, extracts its displayed text, and
// saves the result as a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormG.pdf";
        const string jsonPath = "FormG_page3Stamp.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Pages are 1‑based; get page 3
            Page page = doc.Pages[3];

            // Find the first StampAnnotation on the page
            StampAnnotation stamp = page.Annotations
                                         .OfType<StampAnnotation>()
                                         .FirstOrDefault();

            if (stamp == null)
            {
                Console.Error.WriteLine("No StampAnnotation found on page 3.");
                return;
            }

            // Extract the annotation's text (Contents property holds the displayed text)
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare a simple object for JSON serialization
            var jsonObject = new { Text = stampText };

            // Serialize to JSON with indented formatting
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Stamp text extracted and saved to '{jsonPath}'.");
        }
    }
}