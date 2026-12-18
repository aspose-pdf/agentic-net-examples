// Extract Artifact Subtypes from Page 9 to CSV
//
// Loads a PDF, accesses page 9, iterates over its artifacts, retrieves each artifact's Subtype, and
// writes the index‑Subtype pairs to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "artifacts_page9.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block (document-disposal-with-using rule)
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 9 pages (page-indexing-one-based rule)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document has fewer than 9 pages.");
                return;
            }

            // Retrieve page 9 (1‑based index)
            Page page = doc.Pages[9];

            // Open the CSV file for writing (also inside a using block)
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // Write CSV header
                writer.WriteLine("ArtifactIndex,Subtype");

                // Iterate over all artifacts on the page
                int index = 0;
                foreach (Artifact artifact in page.Artifacts)
                {
                    index++;
                    // Subtype is an enum; use its string representation.
                    // This avoids the null‑conditional operator on a non‑nullable enum.
                    string subtype = artifact.Subtype != null ? artifact.Subtype.ToString() : string.Empty;
                    writer.WriteLine($"{index},{subtype}");
                }
            }
        }

        Console.WriteLine($"Artifact subtype mapping saved to '{outputCsvPath}'.");
    }
}
