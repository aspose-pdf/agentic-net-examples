// Extract Stamp Annotation Texts from PDF to JSON
//
// Loads a PDF, iterates through its pages, extracts the text content of all StampAnnotation
// objects, and saves the combined list as a formatted JSON file.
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
        const string inputPath  = "FormH.pdf";
        const string outputPath = "FormH_allStamps.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            var stampTexts = new List<string>();

            // Pages are 1‑based; iterate accordingly
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only StampAnnotation instances
                    if (annot is StampAnnotation stamp)
                    {
                        // The textual content of a StampAnnotation is stored in the Contents property
                        if (!string.IsNullOrEmpty(stamp.Contents))
                        {
                            stampTexts.Add(stamp.Contents);
                        }
                    }
                }
            }

            // Serialize the collected texts to JSON
            string json = JsonSerializer.Serialize(stampTexts, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Extracted stamp texts saved to '{outputPath}'.");
    }
}