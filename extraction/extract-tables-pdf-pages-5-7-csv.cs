// Extract Tables from PDF Pages 5‑7 to CSV
//
// Demonstrates how to use Aspose.Pdf to absorb tables from a PDF, filter them by page range (pages
// 5 to 7), and combine the rows into a single CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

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
        const string outputCsv = "Pages5to7.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // TableAbsorber extracts tables from the whole document; we will filter by page number later
            TableAbsorber absorber = new TableAbsorber();
            absorber.Visit(doc);

            using (StreamWriter writer = new StreamWriter(outputCsv))
            {
                // Iterate over each absorbed table
                foreach (AbsorbedTable table in absorber.TableList)
                {
                    // Keep only tables that are on pages 5‑7 (AbsorbedTable.PageNum is 1‑based)
                    if (table.PageNum < 5 || table.PageNum > 7)
                        continue;

                    // Iterate over rows of the current table
                    foreach (AbsorbedRow row in table.RowList)
                    {
                        // Prepare an array to hold cell values for the current row
                        string[] cells = new string[row.CellList.Count];

                        for (int i = 0; i < row.CellList.Count; i++)
                        {
                            var cell = row.CellList[i];
                            // Concatenate all text fragments inside the cell (if any)
                            string cellText = string.Join(" ", cell.TextFragments.Select(tf => tf.Text ?? string.Empty));

                            // Escape double quotes by doubling them
                            cellText = cellText.Replace("\"", "\"\"");

                            // Enclose the field in quotes if it contains a comma or a quote
                            if (cellText.Contains(",") || cellText.Contains("\""))
                                cellText = $"\"{cellText}\"";

                            cells[i] = cellText;
                        }

                        // Write the CSV line for the current row
                        writer.WriteLine(string.Join(",", cells));
                    }
                }
            }
        }

        Console.WriteLine($"Tables from pages 5‑7 have been combined into '{outputCsv}'.");
    }
}
