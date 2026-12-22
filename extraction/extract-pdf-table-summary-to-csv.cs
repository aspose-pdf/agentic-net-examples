// Extract Table Summary from PDF to CSV
//
// The example opens a PDF, uses Aspose.Pdf's TableAbsorber to detect tables on each page, and
// writes a CSV file containing each table's index, page number, row count, and column count.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TableAbsorber resides here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string csvOutputPath = "TableSummary.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        StringBuilder csvBuilder = new StringBuilder();
        csvBuilder.AppendLine("TableIndex,PageNumber,RowCount,ColumnCount");

        int tableIndex = 1;

        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(page);

                foreach (var absorbedTable in absorber.TableList)
                {
                    int rowCount = absorbedTable.RowList.Count;
                    int columnCount = 0;
                    if (rowCount > 0)
                    {
                        // Assuming a regular table where each row has the same number of cells
                        columnCount = absorbedTable.RowList[0].CellList.Count;
                    }
                    csvBuilder.AppendLine($"{tableIndex},{pageNum},{rowCount},{columnCount}");
                    tableIndex++;
                }
            }
        }

        File.WriteAllText(csvOutputPath, csvBuilder.ToString());
        Console.WriteLine($"Table summary written to '{csvOutputPath}'.");
    }
}
