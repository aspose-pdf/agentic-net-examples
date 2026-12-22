// Extract and Sort PDF Tables to CSV
//
// Demonstrates how to use Aspose.Pdf to extract tables from a PDF, sort them by page number, and
// export basic table metadata to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "SortedTables.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Collect information about each extracted table
        var tables = new List<AbsorbedTable>();

        // Load PDF and extract tables using TableAbsorber
        using (Document doc = new Document(inputPath))
        {
            TableAbsorber absorber = new TableAbsorber();
            // Fill the absorber with tables from the whole document
            absorber.Visit(doc);

            // absorber.TableList contains AbsorbedTable objects
            tables.AddRange(absorber.TableList);
        }

        // Sort tables by the page number they were found on (AbsorbedTable uses PageNum)
        var sortedTables = tables.OrderBy(t => t.PageNum).ToList();

        // Write sorted table data to CSV
        using (StreamWriter writer = new StreamWriter(csvPath, false))
        {
            // CSV header
            writer.WriteLine("PageNumber,RowCount,ColumnCount,BoundingBox");

            foreach (var table in sortedTables)
            {
                // Row count
                int rowCount = table.RowList.Count;
                // Column count – take the maximum cell count among rows (tables can be ragged)
                int columnCount = table.RowList.Count > 0 ?
                    table.RowList.Max(r => r.CellList.Count) : 0;

                // BoundingBox: LLX,LLY,URX,URY (AbsorbedTable exposes Rectangle, not BoundingBox)
                var rect = table.Rectangle;
                string bboxStr = $"{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}";

                writer.WriteLine($"{table.PageNum},{rowCount},{columnCount},{bboxStr}");
            }
        }

        Console.WriteLine($"Extracted {sortedTables.Count} tables and saved to '{csvPath}'.");
    }
}
