// Extract Stamp Annotation Text from PDF Page to JSON
//
// Loads a PDF, finds the first StampAnnotation on page three, extracts its text content, and writes
// it to a JSON file.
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
        const string pdfPath = "FormB.pdf";
        const string jsonPath = "FormB_page3Stamp.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            const int pageNumber = 3;
            if (pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"PDF has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[pageNumber];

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

            // Extract the text (Contents) of the stamp annotation
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare a simple object for JSON serialization
            var jsonObj = new { Text = stampText };

            // Serialize to JSON with indentation for readability
            string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Stamp text saved to '{jsonPath}'.");
        }
    }
}