// Extract Watermark Texts from First PDF Page to CSV
//
// Loads a PDF, reads all WatermarkArtifact texts on the first page, and writes them to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "watermarks.csv";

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
                // Aspose.Pdf uses 1‑based page indexing
                Page firstPage = doc.Pages[1];

                // Collect all watermark texts from the first page
                List<string> watermarkTexts = new List<string>();
                foreach (Artifact artifact in firstPage.Artifacts)
                {
                    if (artifact is WatermarkArtifact watermark && !string.IsNullOrEmpty(watermark.Text))
                    {
                        watermarkTexts.Add(watermark.Text);
                    }
                }

                // Write the collected texts to a CSV file
                using (StreamWriter writer = new StreamWriter(outputCsvPath, false, System.Text.Encoding.UTF8))
                {
                    // Optional header row
                    writer.WriteLine("WatermarkText");

                    foreach (string text in watermarkTexts)
                    {
                        // Escape double quotes for CSV compliance
                        string escaped = text.Replace("\"", "\"\"");
                        writer.WriteLine($"\"{escaped}\"");
                    }
                }

                Console.WriteLine($"Extracted {watermarkTexts.Count} watermark(s) to '{outputCsvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}