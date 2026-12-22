// Combine PDF Tables into a Single CSV
//
// Shows how to extract all tables from a PDF using Aspose.Pdf's TableAbsorber and write them
// sequentially into one combined CSV file.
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
        const string outputCsv = "AllTables.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Extract all tables using the default TableAbsorber ordering
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(doc); // Populate TableList

                // Write combined tables to a CSV file
                using (StreamWriter writer = new StreamWriter(outputCsv))
                {
                    foreach (var table in absorber.TableList)
                    {
                        foreach (var row in table.RowList)
                        {
                            // Build a CSV line for the current row
                            string line = string.Empty;
                            for (int i = 0; i < row.CellList.Count; i++)
                            {
                                var cell = row.CellList[i];
                                // Concatenate all text fragments inside the cell
                                string cellText = string.Concat(cell.TextFragments.Select(tf => tf.Text));
                                cellText = cellText?.Replace("\"", "\"\"") ?? string.Empty;
                                // Enclose in quotes if the cell contains commas, quotes, or newlines
                                if (cellText.Contains(",") || cellText.Contains("\"") || cellText.Contains("\n"))
                                    cellText = $"\"{cellText}\"";

                                line += (i == 0 ? "" : ",") + cellText;
                            }
                            writer.WriteLine(line);
                        }
                        // Add an empty line to separate tables (optional)
                        writer.WriteLine();
                    }
                }

                Console.WriteLine($"All tables have been combined into '{outputCsv}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
