// Extract Table Cells from PDF to CSV
//
// Demonstrates how to load a PDF, access its tagged structure, locate table elements, and export
// each cell's text to a CSV file with table, row, and column identifiers.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputCsv = "tables.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content (required for structure elements)
                ITaggedContent taggedContent = doc.TaggedContent;
                StructureElement root = taggedContent.RootElement;

                // Find all table elements in the document
                var tables = root.FindElements<TableElement>(true);

                using (StreamWriter writer = new StreamWriter(outputCsv))
                {
                    // Write CSV header
                    writer.WriteLine("TableId,Row,Column,Text");

                    int tableId = 0;
                    foreach (TableElement table in tables)
                    {
                        tableId++;

                        // Find all rows (TableTRElement) within this table
                        var rows = table.FindElements<TableTRElement>(true);
                        int rowIndex = 0;

                        foreach (TableTRElement row in rows)
                        {
                            rowIndex++;
                            int colIndex = 0;

                            // Iterate over child elements of the row to preserve column order
                            foreach (Element child in row.ChildElements)
                            {
                                string cellText = null;

                                if (child is TableTHElement th)
                                {
                                    colIndex++;
                                    cellText = th.ActualText;
                                }
                                else if (child is TableTDElement td)
                                {
                                    colIndex++;
                                    cellText = td.ActualText;
                                }

                                if (cellText != null)
                                {
                                    // Escape double quotes and wrap the text in quotes
                                    string escaped = $"\"{cellText.Replace("\"", "\"\"")}\"";
                                    writer.WriteLine($"{tableId},{rowIndex},{colIndex},{escaped}");
                                }
                            }
                        }
                    }
                }

                Console.WriteLine($"Table data extracted to '{outputCsv}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}