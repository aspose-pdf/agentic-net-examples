// Count Tables on Each PDF Page
//
// Shows how to open a PDF with Aspose.Pdf, iterate through its pages, use TableAbsorber to detect
// tables, and record the number of tables found on each page.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Dictionary to hold page number (1‑based) -> table count
        var pageTableCounts = new Dictionary<int, int>();

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // TableAbsorber extracts tables from a page (it does NOT implement IDisposable)
                TableAbsorber tableAbsorber = new TableAbsorber();
                tableAbsorber.Visit(page);

                // Number of tables detected on this page
                int tableCount = tableAbsorber.TableList.Count;
                pageTableCounts[i] = tableCount;
            }
        }

        // Output the mapping
        Console.WriteLine("Page Number -> Table Count");
        foreach (var kvp in pageTableCounts)
        {
            Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
        }
    }
}
