// Extract Stamp Annotation Text from PDF Page
//
// Loads a PDF, finds the first StampAnnotation on page 3, extracts its text content, and saves the
// information as a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    // Simple DTO for JSON output
    private class StampInfo
    {
        public int PageNumber { get; set; }
        public string Text { get; set; }
    }

    static void Main()
    {
        const string inputPath  = "FormE.pdf";
        const string outputPath = "FormE_page3Stamp.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based; page three is at index 3
            Page page = doc.Pages[3];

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
                Console.Error.WriteLine("No StampAnnotation found on page 3.");
                return;
            }

            // Extract the textual content of the stamp (Contents property)
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare the data to be saved as JSON
            StampInfo info = new StampInfo {
                PageNumber = 3,
                Text = stampText
            };

            // Serialize with indentation for readability
            string json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Stamp text extracted and saved to '{outputPath}'.");
        }
    }
}