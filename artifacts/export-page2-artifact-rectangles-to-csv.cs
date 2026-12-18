// Export Page 2 Artifacts to CSV
//
// Loads a PDF, extracts all artifacts from page two, and writes each artifact's rectangle
// coordinates to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "artifacts_page2.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least two pages (pages are 1‑based)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Document contains fewer than 2 pages.");
                return;
            }

            // Get page 2
            Page page = doc.Pages[2];

            // Open the CSV file for writing
            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                // Write CSV header
                writer.WriteLine("Index,LLX,LLY,URX,URY");

                int index = 0;
                // Iterate all artifacts on the page
                foreach (Artifact artifact in page.Artifacts)
                {
                    // Fully qualified Rectangle to avoid ambiguity with System.Drawing.Rectangle
                    Aspose.Pdf.Rectangle rect = artifact.Rectangle;

                    // Write rectangle coordinates to CSV
                    writer.WriteLine($"{index},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                    index++;
                }
            }
        }

        Console.WriteLine($"Artifacts from page 2 have been written to '{csvPath}'.");
    }
}