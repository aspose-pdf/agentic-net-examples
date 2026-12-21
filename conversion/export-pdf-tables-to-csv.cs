// Export PDF Tables to CSV using ExcelSaveOptions
//
// Demonstrates how to extract tables from a PDF with TableAbsorber, create a temporary PDF
// containing each table, and save the result as CSV using ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputCsv = "TableExport.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Iterate through all pages (1‑based indexing)
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    // Use TableAbsorber (core API) to find tables on the current page
                    var absorber = new TableAbsorber();
                    absorber.Visit(doc.Pages[pageNum]);

                    int tableIndex = 1;
                    foreach (var absorbedTable in absorber.TableList)
                    {
                        // Build a temporary PDF that contains only this table
                        var tempDoc = new Document();
                        var page = tempDoc.Pages.Add();

                        // Determine column count from the first row (if any)
                        int columnCount = absorbedTable.RowList.Count > 0 ? absorbedTable.RowList[0].CellList.Count : 0;
                        var table = new Table();
                        if (columnCount > 0)
                        {
                            // Simple equal column widths – adjust as needed
                            table.ColumnWidths = string.Join(" ", Enumerable.Repeat("100", columnCount));
                        }

                        // Copy rows and cells (text only) into the new table
                        foreach (var row in absorbedTable.RowList)
                        {
                            var newRow = table.Rows.Add();
                            foreach (var cell in row.CellList)
                            {
                                // Extract plain text from the cell
                                string cellText = string.Empty;
                                if (cell.TextFragments != null && cell.TextFragments.Count > 0)
                                {
                                    cellText = string.Concat(cell.TextFragments.Select(tf => tf.Text));
                                }
                                newRow.Cells.Add(cellText);
                            }
                        }

                        page.Paragraphs.Add(table);

                        // Configure ExcelSaveOptions to produce CSV output
                        var csvOptions = new ExcelSaveOptions
                        {
                            Format = ExcelSaveOptions.ExcelFormat.CSV
                        };

                        // Create distinct file names when multiple tables/pages exist
                        string csvPath = (absorber.TableList.Count == 1 && doc.Pages.Count == 1 && tableIndex == 1)
                            ? outputCsv
                            : Path.GetFileNameWithoutExtension(outputCsv) + $"_p{pageNum}_t{tableIndex}.csv";

                        // Save the temporary document as CSV – it will contain only the extracted table
                        tempDoc.Save(csvPath, csvOptions);
                        Console.WriteLine($"Table saved to {csvPath}");

                        tableIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
