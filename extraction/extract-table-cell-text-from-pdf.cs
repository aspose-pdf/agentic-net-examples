// Extract Table Cell Text from PDF using TableAbsorber
//
// Shows how to load a PDF, use TableAbsorber to extract tables, and reconstruct each cell's content
// by concatenating its TextFragments.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // TableAbsorber extracts tables from the document
            TableAbsorber absorber = new TableAbsorber();

            // Visit each page to populate the TableList collection
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                absorber.Visit(doc.Pages[pageNum]);
            }

            Console.WriteLine($"Tables found: {absorber.TableList.Count}");

            int tableIndex = 0;
            // Iterate over each extracted table (AbsorbedTable)
            foreach (var table in absorber.TableList)
            {
                tableIndex++;
                Console.WriteLine($"Table {tableIndex} on page {table.PageNum}:");

                int rowNumber = 0;
                // Iterate over rows (AbsorbedRow)
                foreach (var row in table.RowList)
                {
                    rowNumber++;
                    int colNumber = 0;
                    // Iterate over cells (AbsorbedCell)
                    foreach (var cell in row.CellList)
                    {
                        colNumber++;
                        // Each cell contains a collection of TextFragment objects
                        string cellText = string.Empty;
                        foreach (var fragment in cell.TextFragments)
                        {
                            cellText += fragment.Text;
                        }

                        // Output the reconstructed cell text (trimmed to remove leading/trailing whitespace)
                        Console.WriteLine($"  Cell [{rowNumber}, {colNumber}]: {cellText.Trim()}");
                    }
                }
            }
        }
    }
}
