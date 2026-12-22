// Generate CSV Summary of PDF Tables
//
// The example opens a PDF, uses Aspose.Pdf's TableAbsorber to detect tables on each page, and
// writes a CSV file containing each table's index, page number, row count, and column count.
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
        const string inputPdf = "input.pdf";
        const string csvPath = "tables_summary.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Open the PDF document
        using (Document doc = new Document(inputPdf))
        {
            // Use TableAbsorber (core API) to find tables on each page
            var absorber = new TableAbsorber();
            absorber.Visit(doc);

            using (var writer = new StreamWriter(csvPath))
            {
                // CSV header
                writer.WriteLine("TableIndex,PageNumber,RowCount,ColumnCount");

                int tableIndex = 1;
                foreach (AbsorbedTable absorbedTable in absorber.TableList)
                {
                    // Page number where the table resides (correct member is PageNum)
                    int pageNumber = absorbedTable.PageNum;

                    // Row count – each Row in RowList represents a table row
                    int rowCount = absorbedTable.RowList.Count;

                    // Column count – use the first row (if any) to determine column count
                    int columnCount = 0;
                    if (rowCount > 0)
                    {
                        columnCount = absorbedTable.RowList[0].CellList.Count;
                    }

                    // Write the summary line
                    writer.WriteLine($"{tableIndex},{pageNumber},{rowCount},{columnCount}");
                    tableIndex++;
                }
            }

            Console.WriteLine($"CSV summary written to '{csvPath}'.");
        }
    }
}
