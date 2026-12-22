// Extract Stamp Annotation Text from PDF
//
// Loads a PDF, finds the first StampAnnotation on the first page, extracts its visible text, and
// writes the text to a JSON file.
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
        const string inputPdf = "FormA.pdf";
        const string outputJson = "FormA_stamp.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Pages are 1‑based; get the first page
            Page page = doc.Pages[1];

            // Find the first StampAnnotation on the page
            StampAnnotation stamp = null;
            foreach (Annotation annot in page.Annotations)
            {
                stamp = annot as StampAnnotation;
                if (stamp != null)
                    break;
            }

            if (stamp == null)
            {
                Console.Error.WriteLine("No StampAnnotation found on page 1.");
                return;
            }

            // Extract the text content of the stamp (the Contents property holds the visible text)
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare a simple JSON object
            var jsonObj = new { Text = stampText };
            string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            File.WriteAllText(outputJson, json);
            Console.WriteLine($"Stamp text saved to '{outputJson}'.");
        }
    }
}