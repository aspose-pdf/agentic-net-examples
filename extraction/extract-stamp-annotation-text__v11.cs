// Extract Stamp Annotation Text from PDF Page
//
// Loads a PDF, locates the first StampAnnotation on page three, extracts its text content, and
// saves it as a JSON file.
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
        const string inputPdfPath = "FormH.pdf";
        const string outputJsonPath = "FormH_page3Stamp.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Page indexing in Aspose.Pdf is 1‑based; page 3 is accessed via index 3
                Page page = doc.Pages[3];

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
                    Console.Error.WriteLine("No StampAnnotation found on page 3.");
                    return;
                }

                // Extract the textual content of the stamp (Contents property holds the text)
                string stampText = stamp.Contents ?? string.Empty;

                // Prepare a simple JSON object
                var jsonObj = new { text = stampText };
                string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to the output file
                File.WriteAllText(outputJsonPath, json);
                Console.WriteLine($"Stamp text extracted and saved to '{outputJsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}