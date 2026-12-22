// Save the number of cells in each row of the first table to a text file called RowCellCounts.txt.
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
        const string outputPath = "RowCellCounts.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Access tagged content (requires the PDF to be tagged)
            ITaggedContent taggedContent = doc.TaggedContent;
            StructureElement root = taggedContent.RootElement;

            // Find all table elements in the document (recursive search)
            var tables = root.FindElements<TableElement>(true);

            if (tables.Count == 0)
            {
                Console.WriteLine("No tables found in the document.");
                return;
            }

            // Use the first table found
            TableElement firstTable = tables[0];

            // Find all rows (TableTRElement) within the first table
            var rows = firstTable.FindElements<TableTRElement>(true);

            // Write the cell count for each row to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                foreach (TableTRElement row in rows)
                {
                    int cellCount = 0;

                    // Count both header (TH) and data (TD) cells in the row
                    foreach (Element child in row.ChildElements)
                    {
                        if (child is TableTHElement || child is TableTDElement)
                            cellCount++;
                    }

                    writer.WriteLine(cellCount);
                }
            }

            Console.WriteLine($"Row cell counts saved to '{outputPath}'.");
        }
    }
}