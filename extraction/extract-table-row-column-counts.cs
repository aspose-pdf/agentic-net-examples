// Extract Table Row and Column Counts from PDF
//
// Demonstrates how to use Aspose.Pdf's TableAbsorber to locate tables in a PDF, count their rows
// and columns, and write the statistics to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TableAbsorber lives here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "tables.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // TableAbsorber works on any PDF (tagged or not). If no tables are found we write an empty array.
            var result = new List<object>();
            int tableIndex = 1;

            // Iterate through all pages because tables can be on any page.
            foreach (Page page in doc.Pages)
            {
                var absorber = new TableAbsorber();
                absorber.Visit(page);

                foreach (AbsorbedTable table in absorber.TableList)
                {
                    // Row count is straightforward.
                    int rowCount = table.RowList.Count;
                    // Column count: find the maximum number of cells in any row (handles colspan).
                    int maxColCount = 0;
                    foreach (var row in table.RowList)
                    {
                        // CellList may contain null entries for spanned cells; count non‑null cells.
                        int cellCount = 0;
                        foreach (var cell in row.CellList)
                        {
                            if (cell != null)
                                cellCount++;
                        }
                        if (cellCount > maxColCount)
                            maxColCount = cellCount;
                    }

                    result.Add(new
                    {
                        TableIndex = tableIndex++,
                        Rows = rowCount,
                        Columns = maxColCount,
                        Page = page.Number
                    });
                }
            }

            // Serialize the result to JSON with indentation
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Table statistics written to '{outputJsonPath}'.");
        }
    }
}
