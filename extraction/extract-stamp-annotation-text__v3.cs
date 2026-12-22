// Extract Stamp Annotation Text from PDF Page
//
// Loads a PDF, locates a StampAnnotation on page 3, extracts its text content, and writes the
// information to a JSON file.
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
        const string pdfPath = "FormC.pdf";
        const string jsonPath = "FormC_page3Stamp.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(pdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing.
            const int targetPageNumber = 3;
            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPageNumber];

            // Search for a StampAnnotation on the page.
            StampAnnotation stamp = null;
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is StampAnnotation s)
                {
                    stamp = s;
                    break; // Assuming only one stamp is needed.
                }
            }

            if (stamp == null)
            {
                Console.Error.WriteLine("No StampAnnotation found on page 3.");
                return;
            }

            // Extract the textual content of the stamp.
            // The base Annotation class provides the Contents property.
            string stampText = stamp.Contents ?? string.Empty;

            // Prepare an object to serialize as JSON.
            var jsonObject = new
            {
                Page = targetPageNumber,
                AnnotationType = "Stamp",
                Text = stampText
            };

            // Serialize to JSON.
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file.
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Stamp annotation text saved to '{jsonPath}'.");
        }
    }
}