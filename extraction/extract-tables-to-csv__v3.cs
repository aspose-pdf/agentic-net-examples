// Extract tables and generate a CSV file where each line contains the table index, row index, and
// concatenated cell text.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "tables.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Prepare CSV builder
        StringBuilder csvBuilder = new StringBuilder();

        // Load PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // TableAbsorber extracts tables from the document
            TableAbsorber absorber = new TableAbsorber();

            // Visit the whole document (or each page) to populate TableList
            absorber.Visit(pdfDoc);

            // Iterate over extracted tables
            int tableIndex = 0;
            foreach (var absorbedTable in absorber.TableList)
            {
                int rowIndex = 0;
                foreach (var absorbedRow in absorbedTable.RowList)
                {
                    // Concatenate all cell texts in the current row
                    StringBuilder rowTextBuilder = new StringBuilder();
                    foreach (var absorbedCell in absorbedRow.CellList)
                    {
                        foreach (var fragment in absorbedCell.TextFragments)
                        {
                            string cellText = fragment.Text?.Trim() ?? string.Empty;
                            if (rowTextBuilder.Length > 0)
                                rowTextBuilder.Append(' ');
                            rowTextBuilder.Append(cellText);
                        }
                    }

                    // Escape double quotes for CSV compliance
                    string escapedRowText = rowTextBuilder.ToString().Replace("\"", "\"\"");
                    string csvLine = $"{tableIndex},{rowIndex},\"{escapedRowText}\"";
                    csvBuilder.AppendLine(csvLine);

                    rowIndex++;
                }
                tableIndex++;
            }
        }

        // Write CSV content to file
        try
        {
            File.WriteAllText(outputCsvPath, csvBuilder.ToString(), Encoding.UTF8);
            Console.WriteLine($"Table data exported to '{outputCsvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV: {ex.Message}");
        }
    }
}
