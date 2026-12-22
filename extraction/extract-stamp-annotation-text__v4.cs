// Extract Stamp Annotation Text from PDF Page
//
// Loads a PDF, finds the first StampAnnotation on page three, extracts its visible text, and saves
// it as a JSON file.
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
        const string inputPath = "FormD.pdf";
        const string outputPath = "FormD_page3Stamp.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int pageNumber = 3;
            if (doc.Pages.Count < pageNumber)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[pageNumber];
            StampAnnotation stamp = null;

            // Locate the first StampAnnotation on the page
            foreach (Annotation annot in page.Annotations)
            {
                stamp = annot as StampAnnotation;
                if (stamp != null)
                    break;
            }

            if (stamp == null)
            {
                Console.Error.WriteLine("No StampAnnotation found on page 3.");
                return;
            }

            // The visible text of a StampAnnotation is stored in the Contents property
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare a simple JSON payload
            var payload = new { Text = stampText };
            string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Stamp text saved to '{outputPath}'.");
        }
    }
}