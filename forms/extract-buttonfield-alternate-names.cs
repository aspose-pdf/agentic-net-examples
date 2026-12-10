// Extract ButtonField AlternateNames from a PDF Page
//
// Loads a PDF, selects page 26, gathers the AlternateName values of all ButtonField annotations on
// that page, and writes them to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "button_alternate_names.json";
        const int targetPageNumber = 26; // 1‑based page index

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Verify the requested page exists
            if (targetPageNumber < 1 || targetPageNumber > pdfDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} is out of range. Document has {pdfDoc.Pages.Count} pages.");
                return;
            }

            // Retrieve the specific page (Aspose.Pdf uses 1‑based indexing)
            Page page = pdfDoc.Pages[targetPageNumber];

            // Collect AlternateName values from all ButtonField annotations on the page
            List<string> alternateNames = new List<string>();
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is ButtonField button)
                {
                    // AlternateName may be null; handle gracefully
                    if (!string.IsNullOrEmpty(button.AlternateName))
                        alternateNames.Add(button.AlternateName);
                }
            }

            // Serialize the list to JSON with indentation for readability
            string json = JsonSerializer.Serialize(alternateNames, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Extracted {alternateNames.Count} button alternate names to '{outputJsonPath}'.");
        }
    }
}
