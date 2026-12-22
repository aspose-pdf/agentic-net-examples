// Count Table Rows in PDF and Save to Text File
//
// Loads a PDF, extracts tables using TableAbsorber, counts the rows in each table, and writes the
// row counts to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "TableRows.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block to guarantee disposal
            using (Document doc = new Document(inputPath))
            {
                // -----------------------------------------------------------------
                // Table extraction
                // -----------------------------------------------------------------
                // TableAbsorber works with the Visit(...) method – it cannot be passed to
                // Page.Accept (that overload expects an AnnotationSelector).  Iterate over
                // each page and call Visit(page) to collect tables.
                TableAbsorber tableAbsorber = new TableAbsorber();
                foreach (Page page in doc.Pages)
                {
                    tableAbsorber.Visit(page);
                }

                // -----------------------------------------------------------------
                // Build the output lines (Table 1: X rows, ...)
                // -----------------------------------------------------------------
                List<string> lines = new List<string>();
                int tableIndex = 1;
                foreach (AbsorbedTable table in tableAbsorber.TableList)
                {
                    int rowCount = table.RowList.Count;
                    lines.Add($"Table {tableIndex}: {rowCount} rows");
                    tableIndex++;
                }

                // Write the result to a text file
                File.WriteAllLines(outputPath, lines);
            }

            Console.WriteLine($"Row counts saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
