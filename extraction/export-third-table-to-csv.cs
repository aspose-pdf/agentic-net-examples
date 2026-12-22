// Extract Third Table from PDF to CSV
//
// Shows how to locate the third table in a tagged PDF using Aspose.Pdf, read each cell's text, and
// write the concatenated rows to a CSV file.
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
        const string inputPdf = "input.pdf";
        const string outputCsv = "ThirdTable.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Access tagged content (required to work with logical structure elements)
                ITaggedContent tagged = doc.TaggedContent;

                // Find all table elements in the document (recursive search)
                List<TableElement> tables = tagged.RootElement
                                                   .FindElements<TableElement>(true)
                                                   .ToList();

                if (tables.Count < 3)
                {
                    Console.Error.WriteLine("The document contains fewer than three tables.");
                    return;
                }

                // Get the third table (zero‑based index 2)
                TableElement thirdTable = tables[2];

                // Prepare a list to hold CSV lines
                List<string> csvLines = new List<string>();

                // Helper local function to process a table row (TH or TD)
                void ProcessRow(TableTRElement row)
                {
                    // Collect text from each cell in the row
                    List<string> cellTexts = new List<string>();

                    foreach (Element cell in row.ChildElements)
                    {
                        // Both header (TH) and data (TD) cells inherit from StructureElement
                        if (cell is StructureElement se)
                        {
                            // Use ActualText (or AlternativeText if needed) as the cell content
                            string text = se.ActualText ?? string.Empty;

                            // Escape double quotes by doubling them and wrap the field in quotes
                            string escaped = $"\"{text.Replace("\"", "\"\"")}\"";
                            cellTexts.Add(escaped);
                        }
                    }

                    // Join the cell texts with commas to form a CSV line
                    csvLines.Add(string.Join(",", cellTexts));
                }

                // Process header rows (if any)
                foreach (TableTHeadElement thead in thirdTable.ChildElements.OfType<TableTHeadElement>())
                {
                    foreach (TableTRElement headerRow in thead.ChildElements.OfType<TableTRElement>())
                        ProcessRow(headerRow);
                }

                // Process body rows (if any)
                foreach (TableTBodyElement tbody in thirdTable.ChildElements.OfType<TableTBodyElement>())
                {
                    foreach (TableTRElement bodyRow in tbody.ChildElements.OfType<TableTRElement>())
                        ProcessRow(bodyRow);
                }

                // Process footer rows (if any)
                foreach (TableTFootElement tfoot in thirdTable.ChildElements.OfType<TableTFootElement>())
                {
                    foreach (TableTRElement footRow in tfoot.ChildElements.OfType<TableTRElement>())
                        ProcessRow(footRow);
                }

                // Write all CSV lines to the output file
                File.WriteAllLines(outputCsv, csvLines);
                Console.WriteLine($"Third table extracted to CSV file: {outputCsv}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}