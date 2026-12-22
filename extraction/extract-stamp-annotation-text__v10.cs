// Extract Stamp Annotation Text from PDF and Save as JSON
//
// Loads a PDF, finds the first StampAnnotation on the first page, extracts its text content, and
// writes the text to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "FormH.pdf";
        const string outputPath = "FormH_stamp.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least one page (1‑based indexing)
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("PDF contains no pages.");
                return;
            }

            Page page = doc.Pages[1];

            // Locate the first StampAnnotation on page 1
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

            // Extract the annotation's text (Contents property)
            string stampText = stamp.Contents ?? string.Empty;

            // Create a simple JSON object
            var jsonObject = new { text = stampText };
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Stamp text saved to '{outputPath}'.");
    }
}