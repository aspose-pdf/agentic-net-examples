// Extract Stamp Annotation Text from PDF and Save as JSON
//
// The example opens a PDF, finds the first stamp annotation on the first page, extracts its
// contents, and writes the text to a JSON file.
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
        const string jsonPath = "FormB_stamp.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        using (Document doc = new Document(pdfPath))
        {
            // Pages are 1‑based
            Page page = doc.Pages[1];

            // Find the first StampAnnotation on the page
            StampAnnotation stamp = null;
            foreach (Annotation annot in page.Annotations)
            {
                stamp = annot as StampAnnotation;
                if (stamp != null)
                    break;
            }

            string extractedText = stamp?.Contents ?? string.Empty;

            // Serialize to JSON
            var json = JsonSerializer.Serialize(new { Text = extractedText }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Stamp text saved to '{jsonPath}'.");
    }
}