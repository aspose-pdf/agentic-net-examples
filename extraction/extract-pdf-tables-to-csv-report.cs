// Extract Table Information to CSV from PDF
//
// Loads a PDF, uses Aspose.Pdf's TableAbsorber to locate tables on each page, counts the cells in
// each table, and writes a CSV report with page number, table index, and cell count.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputCsv = "tables_report.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Write CSV
            using (StreamWriter writer = new StreamWriter(outputCsv, false, System.Text.Encoding.UTF8))
            {
                // Header
                writer.WriteLine("PageNumber,TableIndex,CellCount");

                // Iterate over all pages (Aspose.Pdf pages are 1‑based)
                for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber++)
                {
                    // Use TableAbsorber to locate tables on the current page
                    TableAbsorber absorber = new TableAbsorber();
                    absorber.Visit(doc.Pages[pageNumber]);
                    IList<AbsorbedTable> tablesOnPage = absorber.TableList;

                    for (int i = 0; i < tablesOnPage.Count; i++)
                    {
                        AbsorbedTable table = tablesOnPage[i];
                        int tableIndex = i + 1; // 1‑based index per page

                        // Count all cells (header + data) by iterating rows
                        int cellCount = 0;
                        foreach (var row in table.RowList)
                        {
                            cellCount += row.CellList.Count;
                        }

                        writer.WriteLine($"{pageNumber},{tableIndex},{cellCount}");
                    }
                }
            }

            Console.WriteLine($"CSV report generated at '{outputCsv}'.");
        }
    }
}
