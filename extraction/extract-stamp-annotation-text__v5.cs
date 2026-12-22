// Extract Stamp Annotation Text from PDF and Save as JSON
//
// Loads a PDF, finds the first StampAnnotation on the first page, extracts its text content, and
// writes it to a formatted JSON file.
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
        const string inputPath = "FormE.pdf";
        const string outputPath = "FormE_stamp.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least one page (1‑based indexing)
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // Access the first page
            Page page = doc.Pages[1];

            // Locate the first StampAnnotation on the page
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

            // Create a simple object to hold the extracted text
            var payload = new { text = stampText };

            // Serialize the object to formatted JSON
            string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Stamp text saved to '{outputPath}'.");
    }
}