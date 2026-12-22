// Extract Tables from Tagged PDF and Save as JSON
//
// The example loads a tagged PDF, locates all table structures, extracts row and cell text, and
// writes each table to a separate JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document is tagged; otherwise table detection won't work
            // Document does not expose an IsTagged property – check TaggedContent for null instead
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. Table extraction requires a tagged PDF.");
                return;
            }

            // Access the tagged content tree
            ITaggedContent taggedContent = doc.TaggedContent;
            StructureElement root = taggedContent.RootElement;

            // Find all table elements recursively
            var tables = root.FindElements<TableElement>(true);
            int tableIndex = 1;

            foreach (TableElement table in tables)
            {
                // Collect rows; each row is a TableTRElement
                List<List<string>> rows = new List<List<string>>();

                // Find all rows within the current table (including head, body, foot)
                var rowsInTable = table.FindElements<TableTRElement>(true);
                foreach (TableTRElement row in rowsInTable)
                {
                    List<string> cells = new List<string>();

                    // Iterate over cells (TH or TD) in the row
                    foreach (Element cell in row.ChildElements)
                    {
                        if (cell is TableTHElement th)
                        {
                            cells.Add(th.ActualText ?? string.Empty);
                        }
                        else if (cell is TableTDElement td)
                        {
                            cells.Add(td.ActualText ?? string.Empty);
                        }
                    }

                    rows.Add(cells);
                }

                // Serialize rows to JSON with indentation
                string json = JsonSerializer.Serialize(rows, new JsonSerializerOptions { WriteIndented = true });

                // Write to a separate file per table
                string outputFile = $"Table{tableIndex}.json";
                File.WriteAllText(outputFile, json);
                Console.WriteLine($"Table {tableIndex} saved to {outputFile}");

                tableIndex++;
            }

            if (tableIndex == 1)
            {
                Console.WriteLine("No tables were detected in the document.");
            }
        }
    }
}
