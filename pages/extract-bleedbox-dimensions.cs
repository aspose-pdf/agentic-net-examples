// Extract BleedBox Dimensions from PDF Pages
//
// Loads a PDF, iterates through each page, reads the BleedBox rectangle values, and writes the page
// numbers with their dimensions to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    // Model for JSON serialization
    public class PageBleedInfo
    {
        public int PageNumber { get; set; }
        public BleedBoxDimensions BleedBox { get; set; }
    }

    public class BleedBoxDimensions
    {
        public double LLX { get; set; }
        public double LLY { get; set; }
        public double URX { get; set; }
        public double URY { get; set; }
    }

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "bleedboxes.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            var pagesInfo = new List<PageBleedInfo>();

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Fully qualify Rectangle to avoid ambiguity
                Aspose.Pdf.Rectangle bleedRect = doc.Pages[i].BleedBox;

                // BleedBox may be null if not defined; handle gracefully
                if (bleedRect != null)
                {
                    pagesInfo.Add(new PageBleedInfo
                    {
                        PageNumber = i,
                        BleedBox = new BleedBoxDimensions
                        {
                            LLX = bleedRect.LLX,
                            LLY = bleedRect.LLY,
                            URX = bleedRect.URX,
                            URY = bleedRect.URY
                        }
                    });
                }
                else
                {
                    // If BleedBox is undefined, store zeroed dimensions
                    pagesInfo.Add(new PageBleedInfo
                    {
                        PageNumber = i,
                        BleedBox = new BleedBoxDimensions
                        {
                            LLX = 0,
                            LLY = 0,
                            URX = 0,
                            URY = 0
                        }
                    });
                }
            }

            // Serialize list to JSON with indentation for readability
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(pagesInfo, jsonOptions);
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"BleedBox information saved to '{outputJsonPath}'.");
    }
}