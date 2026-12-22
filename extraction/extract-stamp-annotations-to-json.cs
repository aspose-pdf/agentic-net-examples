// Extract Stamp Annotation Texts from PDF to JSON
//
// Loads a PDF, iterates through all pages, extracts the text of each StampAnnotation, and saves the
// combined list as a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "FormB.pdf";
        const string outputPath = "FormB_allStamps.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            var stampTexts = new List<string>();

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Filter only StampAnnotation instances
                    if (annotation is StampAnnotation stamp)
                    {
                        // The textual content of a stamp is stored in the Contents property
                        string text = stamp.Contents ?? string.Empty;
                        stampTexts.Add(text);
                    }
                }
            }

            // Serialize the collected texts to JSON (indented for readability)
            string json = JsonSerializer.Serialize(stampTexts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Extracted stamp texts saved to '{outputPath}'.");
    }
}