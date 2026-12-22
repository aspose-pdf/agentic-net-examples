// Count PDF Low-Level Operators and Export Summary
//
// The example loads a PDF with Aspose.Pdf, iterates through each page's low‑level operators, counts
// how many times each operator type appears, and writes the results to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "operator_counts.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Dictionary to store operator type counts
        var operatorCounts = new Dictionary<string, int>();

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Each page contains a collection of low‑level PDF operators
                foreach (Operator op in page.Contents)
                {
                    string opName = op.GetType().Name;
                    if (operatorCounts.ContainsKey(opName))
                        operatorCounts[opName]++;
                    else
                        operatorCounts[opName] = 1;
                }
            }
        }

        // Prepare summary lines
        var lines = new List<string>();
        foreach (var kvp in operatorCounts)
        {
            lines.Add($"{kvp.Key}: {kvp.Value}");
        }

        // Write the summary to a text file
        File.WriteAllLines(outputPath, lines);
        Console.WriteLine($"Operator summary written to '{outputPath}'.");
    }
}