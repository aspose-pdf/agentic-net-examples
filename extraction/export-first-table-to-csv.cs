// Export First PDF Table to CSV
//
// Shows how to extract the first table from a PDF using Aspose.Pdf's TableAbsorber and write its
// contents to a CSV file.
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
        const string csvPath   = "FirstTable.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Extract tables from the whole document
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(doc); // populate TableList

                if (absorber.TableList.Count == 0)
                {
                    Console.WriteLine("No tables found in the PDF.");
                    return;
                }

                // Get the first extracted table (AbsorbedTable)
                var firstTable = absorber.TableList[0];

                // Write the table to CSV
                using (StreamWriter writer = new StreamWriter(csvPath))
                {
                    foreach (var row in firstTable.RowList)
                    {
                        string[] cells = new string[row.CellList.Count];
                        for (int i = 0; i < row.CellList.Count; i++)
                        {
                            var cell = row.CellList[i];
                            // Concatenate all text fragments inside the cell
                            string cellText = string.Concat(cell.TextFragments.Select(tf => tf.Text));
                            // Escape double quotes for CSV compliance
                            cells[i] = cellText?.Replace("\"", "\"\"");
                        }

                        // Quote fields containing commas, quotes or newlines
                        string line = string.Join(",", Array.ConvertAll(cells, c =>
                            (c != null && (c.Contains(",") || c.Contains("\"") || c.Contains("\n")))
                                ? $"\"{c}\""
                                : c));

                        writer.WriteLine(line);
                    }
                }

                Console.WriteLine($"First table exported to '{csvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
