// Extract Watermark Metadata from PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating each page's artifacts, extracting
// WatermarkArtifact properties (text, opacity, rotation), and exporting the collected data to a
// JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class WatermarkInfo
{
    public string Text { get; set; }
    public double Opacity { get; set; }
    public double Rotation { get; set; }
}

class PageWatermarks
{
    public int PageNumber { get; set; }
    public List<WatermarkInfo> Watermarks { get; set; } = new List<WatermarkInfo>();
}

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "watermarks.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        var result = new List<PageWatermarks>();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                PageWatermarks pageInfo = new PageWatermarks { PageNumber = i };

                // Iterate over all artifacts on the page
                foreach (Artifact artifact in page.Artifacts)
                {
                    // Identify WatermarkArtifact instances
                    if (artifact is WatermarkArtifact watermark)
                    {
                        WatermarkInfo info = new WatermarkInfo
                        {
                            Text = watermark.Text,
                            Opacity = watermark.Opacity,
                            Rotation = watermark.Rotation
                        };
                        pageInfo.Watermarks.Add(info);
                    }
                }

                // Add page entry even if no watermarks (optional)
                result.Add(pageInfo);
            }
        }

        // Serialize to JSON with indentation
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(result, jsonOptions);

        // Write JSON to file
        File.WriteAllText(outputJsonPath, json);
        Console.WriteLine($"Watermark metadata exported to '{outputJsonPath}'.");
    }
}
