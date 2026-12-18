// Compare PDFs Page‑by‑Page with Exclusion Areas and Save JSON Diff
//
// Loads two PDF documents, defines exclusion rectangles for the first file, compares them page by
// page using text comparison, and writes the resulting diff operations to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;

class Program
{
    static void Main()
    {
        const string pdfPath1 = "doc1.pdf";
        const string pdfPath2 = "doc2.pdf";
        const string diffPath = "diff.json";

        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Define areas to exclude from comparison on the first document.
        // Coordinates are in points: lower-left x, lower-left y, upper-right x, upper-right y.
        var excludeAreas1 = new List<Aspose.Pdf.Rectangle>
        {
            // Example exclusion rectangle (adjust as needed).
            new Aspose.Pdf.Rectangle(0, 750, 595, 842)
        };

        // Build comparison options and assign the exclusion list.
        var comparisonOptions = new ComparisonOptions
        {
            // ExcludeAreas1 expects an array, not a List.
            ExcludeAreas1 = excludeAreas1.ToArray()
        };

        // Load both PDFs within using blocks for deterministic disposal.
        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Perform page‑by‑page text comparison, applying the exclusion areas.
            var diffOperations = TextPdfComparer.CompareDocumentsPageByPage(doc1, doc2, comparisonOptions);

            // Serialize the diff operations to JSON.
            string jsonDiff = JsonSerializer.Serialize(diffOperations, new JsonSerializerOptions { WriteIndented = true });

            // Persist the JSON diff to a file.
            File.WriteAllText(diffPath, jsonDiff);
        }

        Console.WriteLine($"Comparison diff saved to '{diffPath}'.");
    }
}
