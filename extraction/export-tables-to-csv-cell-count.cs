// Export PDF Tables to CSV with Cell Count
//
// Extracts tables from a tagged PDF using Aspose.Pdf, writes each row to a CSV file and appends a
// column that records the number of cells in that row.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    // Helper to escape CSV fields according to RFC 4180
    static string EscapeCsv(string field)
    {
        if (field == null) return "";
        bool mustQuote = field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r');
        if (mustQuote)
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }
        return field;
    }

    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputCsvPath = "tables.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPdfPath))
            {
                // Check if the PDF is tagged by verifying TaggedContent is not null
                if (doc.TaggedContent == null)
                {
                    Console.Error.WriteLine("The PDF is not a tagged document; table extraction is not possible.");
                    return;
                }

                ITaggedContent taggedContent = doc.TaggedContent;

                // Find all table elements in the structure tree (recursive search)
                var tables = taggedContent.RootElement.FindElements<TableElement>(true);

                using (StreamWriter writer = new StreamWriter(outputCsvPath))
                {
                    int tableIndex = 0;
                    foreach (TableElement table in tables)
                    {
                        tableIndex++;

                        // Collect all row elements from the table (thead, tbody, tfoot)
                        var rowElements = new List<TableTRElement>();

                        // Helper to add rows from a specific section element
                        void AddRowsFromSection(Element section)
                        {
                            if (section is TableTHeadElement thead)
                                rowElements.AddRange(thead.ChildElements.OfType<TableTRElement>());
                            else if (section is TableTBodyElement tbody)
                                rowElements.AddRange(tbody.ChildElements.OfType<TableTRElement>());
                            else if (section is TableTFootElement tfoot)
                                rowElements.AddRange(tfoot.ChildElements.OfType<TableTRElement>());
                        }

                        // Iterate over direct children of the table (sections)
                        foreach (Element child in table.ChildElements)
                        {
                            AddRowsFromSection(child);
                        }

                        int rowIndex = 0;
                        foreach (TableTRElement row in rowElements)
                        {
                            rowIndex++;

                            // Extract cell texts (TH and TD elements)
                            var cellTexts = new List<string>();
                            foreach (Element cell in row.ChildElements)
                            {
                                if (cell is TableTHElement th)
                                    cellTexts.Add(th.ActualText ?? string.Empty);
                                else if (cell is TableTDElement td)
                                    cellTexts.Add(td.ActualText ?? string.Empty);
                            }

                            int cellCount = cellTexts.Count;

                            // Build CSV line: TableIndex,RowIndex,Cell1,Cell2,...,CellCount
                            var csvFields = new List<string>
                            {
                                EscapeCsv(tableIndex.ToString()),
                                EscapeCsv(rowIndex.ToString())
                            };
                            csvFields.AddRange(cellTexts.Select(EscapeCsv));
                            csvFields.Add(EscapeCsv(cellCount.ToString()));

                            writer.WriteLine(string.Join(",", csvFields));
                        }
                    }
                }

                Console.WriteLine($"Table data exported to CSV: {outputCsvPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
