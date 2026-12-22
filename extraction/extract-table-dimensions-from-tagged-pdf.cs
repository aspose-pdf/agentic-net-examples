// Create a report listing each table's dimensions (rows and columns) and save it as
// TableDimensions.txt.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "TableDimensions.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Access the tagged content (required for structural elements like tables)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Prepare a StringBuilder to accumulate the report lines
            StringBuilder report = new StringBuilder();

            // Find all TableElement instances in the structure tree (recursive search)
            var tables = taggedContent.RootElement.FindElements<TableElement>(true);

            foreach (TableElement table in tables)
            {
                // Count all rows (TableTRElement) within the table (including thead, tbody, tfoot)
                var allRows = table.FindElements<TableTRElement>(true);
                int rowCount = allRows.Count;

                // Determine column count from the first row (if any)
                int colCount = 0;
                TableTRElement firstRow = allRows.FirstOrDefault();
                if (firstRow != null)
                {
                    // Cells are either TableTHElement (header) or TableTDElement (data)
                    colCount = firstRow.ChildElements
                                      .Count(e => e is TableTHElement || e is TableTDElement);
                }

                // Append the dimensions for this table to the report
                report.AppendLine($"Table: {rowCount} rows x {colCount} columns");
            }

            // Write the report to the output text file
            File.WriteAllText(reportPath, report.ToString());

            Console.WriteLine($"Table dimensions report saved to '{reportPath}'.");
        }
    }
}