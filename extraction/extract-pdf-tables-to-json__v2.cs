// Extract PDF Tables to JSON
//
// Shows how to use Aspose.Pdf's TableAbsorber to extract tables from a PDF, convert them into a
// nested list of cell texts, and serialize the structure to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "tables.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // List to hold all tables from the document.
        // Each table -> list of rows -> list of cell texts.
        var allTables = new List<List<List<string>>>();

        // Open the PDF inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement).
            for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
            {
                Page page = pdfDoc.Pages[pageIndex];

                // TableAbsorber extracts tables from a page.
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(page); // <-- correct method

                // Process each extracted (absorbed) table.
                foreach (var absorbedTable in absorber.TableList)
                {
                    var rows = new List<List<string>>();

                    foreach (var absorbedRow in absorbedTable.RowList)
                    {
                        var cells = new List<string>();

                        foreach (var absorbedCell in absorbedRow.CellList)
                        {
                            // Concatenate all text fragments inside the cell.
                            string cellText = string.Empty;
                            foreach (var fragment in absorbedCell.TextFragments)
                            {
                                cellText += fragment.Text;
                            }
                            cells.Add(cellText?.Trim() ?? string.Empty);
                        }

                        rows.Add(cells);
                    }

                    allTables.Add(rows);
                }
            }
        }

        // Serialize the table structure to JSON (indented for readability).
        string json = JsonSerializer.Serialize(allTables, new JsonSerializerOptions { WriteIndented = true });

        // Write JSON to the output file.
        File.WriteAllText(outputJsonPath, json);
        Console.WriteLine($"Extracted tables saved to '{outputJsonPath}'.");
    }
}
