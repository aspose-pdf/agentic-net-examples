// Extract Tables from PDF and Summarize to CSV
//
// Loads a PDF, uses Aspose.Pdf's TableAbsorber to detect tables, counts the cells in each table,
// and writes a CSV file containing table index, page number, and cell count.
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
        const string outputCsv = "tables_summary.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Extract tables from the whole document
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(doc); // populate absorber.TableList

                // Create CSV file and write header
                using (StreamWriter writer = new StreamWriter(outputCsv))
                {
                    writer.WriteLine("TableIndex,PageNumber,CellCount");

                    int tableIndex = 1;
                    // Iterate over each detected table
                    foreach (AbsorbedTable table in absorber.TableList)
                    {
                        int pageNumber = table.PageNum; // Correct property name
                        int cellCount = 0;

                        // Count cells in all rows of the table
                        foreach (var row in table.RowList)
                        {
                            cellCount += row.CellList.Count;
                        }

                        // Write summary line for the current table
                        writer.WriteLine($"{tableIndex},{pageNumber},{cellCount}");
                        tableIndex++;
                    }
                }

                Console.WriteLine($"Table summary CSV saved to '{outputCsv}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
