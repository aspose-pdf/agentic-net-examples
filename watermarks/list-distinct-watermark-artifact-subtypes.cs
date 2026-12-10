// List Distinct Watermark Artifact Subtypes in a PDF
//
// Loads a PDF, scans each page for artifacts of subtype "Watermark", collects the distinct
// watermark subtypes, and outputs them as a JSON array.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Collect distinct watermark artifact subtypes
            HashSet<string> watermarkSubtypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Iterate over all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Each page may contain artifacts (e.g., watermarks, headers, footers)
                foreach (Artifact artifact in page.Artifacts)
                {
                    // Compare the Subtype as a string to stay compatible across Aspose.PDF versions
                    if (artifact.Subtype != null &&
                        artifact.Subtype.ToString().Equals("Watermark", StringComparison.OrdinalIgnoreCase))
                    {
                        // Store the subtype name (e.g., "Watermark")
                        watermarkSubtypes.Add(artifact.Subtype.ToString());
                    }
                }
            }

            // Serialize the distinct subtypes to a JSON array
            string json = JsonSerializer.Serialize(watermarkSubtypes);
            Console.WriteLine(json);
        }
    }
}
