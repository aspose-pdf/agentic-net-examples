// Extract Tables from PDF to Plain Text
//
// Shows how to use Aspose.Pdf's TableAbsorber to locate visual tables on each PDF page and write
// each cell's text to a plain‑text report.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";   // source PDF
        const string outputPath = "tables.txt"; // plain‑text report

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Document and StreamWriter implement IDisposable – wrap in using per global rule
        using (Document doc = new Document(inputPath))
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            // Pages are 1‑based (see global rule)
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                // TableAbsorber extracts visual tables from a page – use Visit(page)
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(page);

                // Skip pages without tables
                if (absorber.TableList.Count == 0)
                    continue;

                writer.WriteLine($"Page {pageNum}:");

                int tableIdx = 1;
                foreach (AbsorbedTable table in absorber.TableList)
                {
                    writer.WriteLine($"  Table {tableIdx}:");
                    int rowIdx = 1;
                    foreach (AbsorbedRow row in table.RowList)
                    {
                        writer.Write($"    Row {rowIdx}: ");
                        int cellIdx = 1;
                        foreach (AbsorbedCell cell in row.CellList)
                        {
                            // Concatenate all text fragments inside the cell
                            string cellText = string.Empty;
                            foreach (TextFragment frag in cell.TextFragments)
                                cellText += frag.Text;
                            cellText = cellText?.Trim() ?? string.Empty;
                            writer.Write($"[Cell {cellIdx}] \"{cellText}\" ");
                            cellIdx++;
                        }
                        writer.WriteLine();
                        rowIdx++;
                    }
                    tableIdx++;
                }
            }
        }

        Console.WriteLine($"Table extraction completed. Results saved to '{outputPath}'.");
    }
}
