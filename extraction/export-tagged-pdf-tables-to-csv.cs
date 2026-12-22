// Write each table's cell contents to a CSV file, preserving the original row and column order.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "ExtractedTables";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Access tagged content – required to locate table structures
            ITaggedContent taggedContent = doc.TaggedContent;

            // Root element of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Find all TableElement instances recursively
            var tables = root.FindElements<TableElement>(true);

            int tableIndex = 1;
            foreach (TableElement table in tables)
            {
                // Prepare CSV file for the current table
                string csvPath = Path.Combine(outputFolder, $"table{tableIndex}.csv");
                using (StreamWriter writer = new StreamWriter(csvPath))
                {
                    // Collect all rows from the table (thead, tbody, tfoot)
                    List<TableTRElement> rows = new List<TableTRElement>();

                    foreach (Element section in table.ChildElements)
                    {
                        switch (section)
                        {
                            case TableTHeadElement thead:
                                rows.AddRange(thead.ChildElements.OfType<TableTRElement>());
                                break;
                            case TableTBodyElement tbody:
                                rows.AddRange(tbody.ChildElements.OfType<TableTRElement>());
                                break;
                            case TableTFootElement tfoot:
                                rows.AddRange(tfoot.ChildElements.OfType<TableTRElement>());
                                break;
                        }
                    }

                    // Write each row to the CSV, preserving column order
                    foreach (TableTRElement row in rows)
                    {
                        // Cells can be TH (header) or TD (data) elements
                        var cells = row.ChildElements
                                       .OfType<StructureElement>()
                                       .Where(c => c is TableTHElement || c is TableTDElement);

                        List<string> cellTexts = new List<string>();
                        foreach (StructureElement cell in cells)
                        {
                            // ActualText holds the cell's displayed text
                            string text = cell.ActualText ?? string.Empty;

                            // Escape CSV special characters
                            if (text.Contains("\""))
                                text = text.Replace("\"", "\"\"");

                            if (text.Contains(",") || text.Contains("\"") || text.Contains("\n"))
                                text = $"\"{text}\"";

                            cellTexts.Add(text);
                        }

                        // Join cells with commas and write the line
                        writer.WriteLine(string.Join(",", cellTexts));
                    }
                }

                Console.WriteLine($"Table {tableIndex} extracted to: {csvPath}");
                tableIndex++;
            }

            if (tables.Count == 0)
                Console.WriteLine("No tables were found in the PDF.");
        }
    }
}