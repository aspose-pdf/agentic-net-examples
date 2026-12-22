// Extract Tables from PDF and Save to CSV
//
// Demonstrates using Aspose.Pdf's TableAbsorber to extract tables from a PDF document and serialize
// the extracted data into a CSV file.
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
        const string csvPath = "TablesList.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Extract tables from all pages using the core TableAbsorber API
            TableAbsorber absorber = new TableAbsorber();
            foreach (Page page in doc.Pages)
            {
                absorber.Visit(page); // populate absorber.TableList for each page
            }

            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                int tableIndex = 1;
                foreach (AbsorbedTable table in absorber.TableList)
                {
                    // Optional header to identify each table
                    writer.WriteLine($"# Table {tableIndex}");

                    foreach (AbsorbedRow row in table.RowList)
                    {
                        var cells = row.CellList.Select(cell =>
                        {
                            // Concatenate all text fragments inside the cell
                            string cellText = string.Concat(cell.TextFragments.Select(tf => tf.Text));
                            return EscapeCsv(cellText);
                        });
                        writer.WriteLine(string.Join(",", cells));
                    }

                    writer.WriteLine(); // blank line between tables
                    tableIndex++;
                }
            }
        }

        Console.WriteLine($"Tables extracted to '{csvPath}'.");
    }

    // Escape CSV fields according to RFC 4180
    static string EscapeCsv(string field)
    {
        if (field == null) return string.Empty;
        bool mustQuote = field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r');
        if (mustQuote)
        {
            string escaped = field.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        return field;
    }
}
