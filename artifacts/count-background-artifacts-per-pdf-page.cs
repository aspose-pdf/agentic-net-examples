// Count Background Artifacts per PDF Page
//
// Loads a PDF with Aspose.Pdf, iterates each page to count BackgroundArtifact objects, and writes a
// summary text file with the counts.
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
        const string inputPdf = "input.pdf";
        const string summaryPath = "summary.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            var summaryLines = new List<string>();

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Count BackgroundArtifact objects on the page by iterating the ArtifactCollection
                int bgCount = 0;
                if (page.Artifacts != null)
                {
                    foreach (var artifact in page.Artifacts)
                    {
                        if (artifact is BackgroundArtifact)
                            bgCount++;
                    }
                }

                summaryLines.Add($"Page {i}: {bgCount} background artifact(s)");
            }

            // Write the summary to a text file
            File.WriteAllLines(summaryPath, summaryLines);
        }

        Console.WriteLine($"Summary written to '{summaryPath}'.");
    }
}
