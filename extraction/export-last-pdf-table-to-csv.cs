// Export only the last extracted table to a CSV file named LastTable.csv.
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
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "LastTable.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Extract tables from the document using TableAbsorber
            TableAbsorber tableAbsorber = new TableAbsorber();
            // Visit the whole document (or each page) to populate TableList
            tableAbsorber.Visit(doc);

            var tables = tableAbsorber.TableList;

            if (tables == null || tables.Count == 0)
            {
                Console.WriteLine("No tables were found in the document.");
                return;
            }

            // Retrieve the last extracted table (0‑based index)
            var lastTable = tables[tables.Count - 1];

            // Write the table data to a CSV file
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                foreach (var row in lastTable.RowList)
                {
                    string[] cellTexts = new string[row.CellList.Count];
                    for (int i = 0; i < row.CellList.Count; i++)
                    {
                        var cell = row.CellList[i];
                        // Concatenate all text fragments inside the cell
                        string text = string.Join(" ", cell.TextFragments.Select(tf => tf.Text ?? string.Empty));
                        // Escape CSV special characters
                        if (text.Contains(",") || text.Contains("\"") || text.Contains("\n"))
                        {
                            text = $"\"{text.Replace("\"", "\"\"")}\"";
                        }
                        cellTexts[i] = text;
                    }
                    writer.WriteLine(string.Join(",", cellTexts));
                }
            }

            Console.WriteLine($"Last extracted table saved to '{outputCsvPath}'.");
        }
    }
}
