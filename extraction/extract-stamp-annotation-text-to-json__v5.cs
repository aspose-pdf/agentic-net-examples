// Load FormD.pdf, get first StampAnnotation on page one, extract its text, and save to
// FormD_stamp.json.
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
        const string pdfPath = "FormD.pdf";
        const string jsonPath = "FormD_stamp.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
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

            // Extract the textual content of the annotation (Contents property)
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare an object to serialize as JSON
            var jsonObject = new
            {
                StampText = stampText
            };

            // Serialize to JSON and write to file
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Stamp text extracted and saved to '{jsonPath}'.");
        }
    }
}