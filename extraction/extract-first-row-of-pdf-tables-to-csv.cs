// Extract First Row of Each PDF Table to CSV
//
// Shows how to use Aspose.Pdf's TableAbsorber to extract tables from a PDF document and write the
// first row of each table into a CSV file.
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
        const string csvPath   = "FirstRows.csv";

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
                // Extract all tables from the document
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(doc); // populate TableList for all pages

                // Write the first row of each table to a CSV file
                using (StreamWriter writer = new StreamWriter(csvPath))
                {
                    foreach (AbsorbedTable table in absorber.TableList)
                    {
                        // Ensure the table has at least one row
                        if (table.RowList.Count > 0)
                        {
                            var firstRow = table.RowList[0];
                            string[] cellTexts = new string[firstRow.CellList.Count];

                            for (int i = 0; i < firstRow.CellList.Count; i++)
                            {
                                cellTexts[i] = EscapeCsv(GetCellText(firstRow.CellList[i]));
                            }

                            writer.WriteLine(string.Join(",", cellTexts));
                        }
                    }
                }

                Console.WriteLine($"First rows saved to '{csvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Helper to concatenate all TextFragments inside a cell
    static string GetCellText(AbsorbedCell cell)
    {
        if (cell == null) return string.Empty;
        return string.Join(" ", cell.TextFragments.Select(tf => tf.Text));
    }

    // Helper to escape commas, quotes and line breaks in CSV fields
    static string EscapeCsv(string input)
    {
        if (input == null) return string.Empty;
        bool mustQuote = input.Contains(",") || input.Contains("\"") || input.Contains("\n") || input.Contains("\r");
        if (mustQuote)
        {
            string escaped = input.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        return input;
    }
}
