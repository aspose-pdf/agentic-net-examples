// Extract PDF Table Summary to CSV
//
// Loads a PDF, accesses its tagged structure to locate tables, counts rows, columns, and cells for
// each table, and writes the summary to a CSV file.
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
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "tables_summary.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdfPath))
        {
            // Access tagged content (required for structural elements like tables)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Find all TableElement objects in the structure tree
            IList<TableElement> tables = taggedContent.RootElement.FindElements<TableElement>(true);

            // Prepare CSV writer
            using (StreamWriter writer = new StreamWriter(outputCsvPath))
            {
                // Write CSV header
                writer.WriteLine("TableIndex,RowCount,ColumnCount,TotalCellCount");

                // Process each table
                for (int i = 0; i < tables.Count; i++)
                {
                    TableElement table = tables[i];

                    // Collect all rows from THead, TBody, TFoot
                    List<TableTRElement> rows = new List<TableTRElement>();

                    // Helper to extract rows from a section element (e.g., TableTHeadElement)
                    void AddRowsFromSection(Element section)
                    {
                        if (section is TableTHeadElement || section is TableTBodyElement || section is TableTFootElement)
                        {
                            foreach (Element child in section.ChildElements)
                            {
                                if (child is TableTRElement row)
                                    rows.Add(row);
                            }
                        }
                    }

                    // Iterate over direct children of the table (sections)
                    foreach (Element child in table.ChildElements)
                    {
                        AddRowsFromSection(child);
                    }

                    int rowCount = rows.Count;
                    int columnCount = 0;
                    int totalCellCount = 0;

                    // Determine column count (max cells in any row) and total cells
                    foreach (TableTRElement row in rows)
                    {
                        int cellCountInRow = row.ChildElements.Count(child =>
                            child is TableTHElement || child is TableTDElement);
                        totalCellCount += cellCountInRow;
                        if (cellCountInRow > columnCount)
                            columnCount = cellCountInRow;
                    }

                    // Write summary for this table
                    writer.WriteLine($"{i + 1},{rowCount},{columnCount},{totalCellCount}");
                }
            }

            Console.WriteLine($"Table summary CSV saved to '{outputCsvPath}'.");
        }
    }
}