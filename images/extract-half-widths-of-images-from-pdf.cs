// Extract Half Widths of Images from PDF
//
// Opens a PDF, iterates over each page's images, reads each image's width, computes half of that
// width, and writes the values to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "imageWidths.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // List to hold half‑width values for each image
        List<double> halfWidths = new List<double>();

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate over all images on the page
                foreach (XImage img in page.Resources.Images)
                {
                    // Width is a double (points). Compute half of it.
                    double half = img.Width / 2.0;
                    halfWidths.Add(half);
                }
            }
        }

        // Serialize the list to JSON
        string json = JsonSerializer.Serialize(halfWidths, new JsonSerializerOptions { WriteIndented = true });

        // Write JSON to file
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Half‑width values saved to '{outputJsonPath}'.");
    }
}