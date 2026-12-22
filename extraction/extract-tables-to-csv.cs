// Export PDF Tables to CSV using ExcelSaveOptions
//
// Demonstrates how to extract tables from a PDF with TableAbsorber, build a temporary PDF document
// for each table, and save them as separate CSV files by configuring ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;   // TableAbsorber resides here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "CsvTables";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Extract all tables from the document
            TableAbsorber absorber = new TableAbsorber();
            absorber.Visit(pdfDoc); // populate TableList

            // Configure ExcelSaveOptions to produce CSV output
            ExcelSaveOptions csvOptions = new ExcelSaveOptions
            {
                Format = ExcelSaveOptions.ExcelFormat.CSV
            };

            // Iterate over each extracted table and save it as a CSV file
            int tableIndex = 1;
            foreach (var absorbedTable in absorber.TableList)
            {
                // Build a temporary PDF document that contains a single Aspose.Pdf.Table
                Document tempDoc = new Document();
                Page tempPage = tempDoc.Pages.Add();
                Table pdfTable = new Table();

                // Populate the Aspose.Pdf.Table with the data from the absorbed table
                foreach (var row in absorbedTable.RowList)
                {
                    var pdfRow = pdfTable.Rows.Add();
                    foreach (var cell in row.CellList)
                    {
                        // Concatenate all text fragments inside the cell
                        string cellText = string.Join(" ", cell.TextFragments.Select(tf => tf.Text));
                        pdfRow.Cells.Add(cellText);
                    }
                }

                tempPage.Paragraphs.Add(pdfTable);

                // Save the temporary document as CSV – each table becomes a separate CSV file
                string csvPath = Path.Combine(outputFolder, $"Table_{tableIndex}.csv");
                tempDoc.Save(csvPath, csvOptions);
                Console.WriteLine($"Saved table {tableIndex} to CSV: {csvPath}");
                tableIndex++;
            }
        }

        Console.WriteLine("All tables have been exported to CSV.");
    }
}
