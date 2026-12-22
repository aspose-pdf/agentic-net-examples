// Extract Stamp Annotation Text from PDF and Save as JSON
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
        const string inputPath  = "FormF.pdf";
        const string outputPath = "FormF_stamp.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("Document has no pages.");
                return;
            }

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

            // Extract the textual content of the stamp.
            // The visible text is stored in the Contents property.
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare a simple object to serialize as JSON
            var jsonObj = new
            {
                StampText = stampText
            };

            // Serialize to JSON with indentation for readability
            string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Stamp text extracted and saved to '{outputPath}'.");
        }
    }
}