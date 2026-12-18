// Compare Two PDFs and Export Comparison Statistics to JSON
//
// Loads two PDF files, performs a page‑by‑page text comparison using Aspose.Pdf, gathers difference
// statistics, and saves them as a formatted JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;

class Program
{
    static void Main()
    {
        const string firstPdfPath = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string statsJsonPath = "comparison_stats.json";

        if (!File.Exists(firstPdfPath) || !File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document doc1 = new Document(firstPdfPath))
        using (Document doc2 = new Document(secondPdfPath))
        {
            // Perform a text‑based comparison. The API returns a list per page where each inner list
            // contains DiffOperation objects describing the differences on that page.
            List<List<DiffOperation>> pageDiffs = TextPdfComparer.CompareDocumentsPageByPage(
                doc1,
                doc2,
                new ComparisonOptions()
            );

            // Build a simple statistics object – total pages compared, total differences, and a per‑page count.
            var stats = new
            {
                TotalPages = pageDiffs.Count,
                TotalDifferences = pageDiffs.Sum(p => p.Count),
                DifferencesPerPage = pageDiffs
                    .Select((diffs, index) => new { Page = index + 1, Count = diffs.Count })
                    .ToArray()
            };

            // Serialize the statistics to JSON with indentation for readability
            string json = JsonSerializer.Serialize(
                stats,
                new JsonSerializerOptions { WriteIndented = true }
            );

            // Save the JSON to the specified file
            File.WriteAllText(statsJsonPath, json);
        }

        Console.WriteLine($"Comparison statistics saved to '{statsJsonPath}'.");
    }
}
