// Load FormG.pdf, get first StampAnnotation on page one, extract its text, and save to
// FormG_stamp.json.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormG.pdf";
        const string outputJson = "FormG_stamp.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            Page page = doc.Pages[1];

            // Find the first StampAnnotation on the page
            StampAnnotation stamp = null;
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is StampAnnotation sa)
                {
                    stamp = sa;
                    break;
                }
            }

            if (stamp == null)
            {
                Console.Error.WriteLine("No StampAnnotation found on page 1.");
                return;
            }

            // Extract the textual content of the stamp (Contents property holds the text)
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare a simple object to serialize as JSON
            var jsonObj = new { stampText };

            // Serialize to JSON with indentation for readability
            string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(outputJson, json);

            Console.WriteLine($"Stamp text extracted and saved to '{outputJson}'.");
        }
    }
}