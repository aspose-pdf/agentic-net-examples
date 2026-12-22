// Extract First Row of Each PDF Table to CSV
//
// Loads a PDF, detects tables using Aspose.Pdf's TableAbsorber, and writes only the first row of
// each table to a CSV file with proper escaping.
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
        const string inputPath = "input.pdf";
        const string outputCsv = "tables_first_rows.csv";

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
                // Extract tables from the document
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(doc);

                // Write CSV output
                using (StreamWriter writer = new StreamWriter(outputCsv))
                {
                    // Iterate each detected table
                    foreach (var table in absorber.TableList) // AbsorbedTable
                    {
                        // Process only if the table has at least one row
                        if (table.RowList.Count > 0)
                        {
                            var firstRow = table.RowList[0]; // AbsorbedRow
                            bool firstCell = true;

                            // Iterate cells of the first row
                            foreach (var cell in firstRow.CellList) // AbsorbedCell
                            {
                                // Concatenate all text fragments inside the cell
                                string cellText = string.Empty;
                                foreach (var fragment in cell.TextFragments)
                                {
                                    cellText += fragment.Text;
                                }

                                // Escape for CSV
                                string text = cellText?.Replace("\"", "\"\"");
                                if (!string.IsNullOrEmpty(text) && (text.Contains(",") || text.Contains("\"")))
                                    text = $"\"{text}\"";

                                if (!firstCell) writer.Write(",");
                                writer.Write(text ?? string.Empty);
                                firstCell = false;
                            }

                            writer.WriteLine(); // End of CSV line for this table
                        }
                    }
                }

                Console.WriteLine($"CSV saved to '{outputCsv}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
