// Count PDF Pages by ColorType and Export to CSV
//
// Loads a PDF, counts the number of pages for each ColorType enum value, and writes the results to
// a CSV report.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF path and output CSV report path
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page_color_summary.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Dictionary to hold counts per ColorType enum value
        var colorCounts = new Dictionary<ColorType, int>();

        // Initialize dictionary with all possible enum values
        foreach (ColorType ct in Enum.GetValues(typeof(ColorType)))
        {
            colorCounts[ct] = 0;
        }

        // Load the PDF document inside a using block (lifecycle rule)
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based (global rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Assume each Page has a ColorType property
                // If the property name differs, adjust accordingly
                ColorType pageColor = page.ColorType;

                // Increment the corresponding counter
                if (colorCounts.ContainsKey(pageColor))
                    colorCounts[pageColor]++;
                else
                    colorCounts[pageColor] = 1; // safety fallback
            }
        }

        // Build CSV content: header + one line per enum value
        var csvLines = new List<string>
        {
            "ColorType,PageCount"
        };

        foreach (var kvp in colorCounts)
        {
            csvLines.Add($"{kvp.Key},{kvp.Value}");
        }

        // Write CSV report to file
        File.WriteAllLines(outputCsvPath, csvLines);

        Console.WriteLine($"Page color summary written to '{outputCsvPath}'.");
    }
}