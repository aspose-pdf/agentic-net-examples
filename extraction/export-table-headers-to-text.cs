// Export Table Headers from PDF to Text Files
//
// Shows how to locate the header (thead) row of each table in a tagged PDF using Aspose.Pdf,
// extract the cell texts, and write each header to a separate .txt file.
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
        const string outputFolder = "TableHeaders";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Access tagged content (required for structural elements like tables)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Find all table elements in the document (recursive search)
            var tables = root.FindElements<TableElement>(true);

            int tableIndex = 1;
            foreach (TableElement table in tables)
            {
                // Find the table header (thead) element, if any
                var theads = table.FindElements<TableTHeadElement>(true);
                if (theads.Count == 0)
                {
                    // No header for this table; skip to next
                    tableIndex++;
                    continue;
                }

                // Assuming a single thead per table; take the first
                TableTHeadElement thead = theads[0];

                // Collect header cell texts
                var headerTexts = new System.Collections.Generic.List<string>();

                // Iterate over rows in the header
                foreach (Element rowElem in thead.ChildElements)
                {
                    if (rowElem is TableTRElement headerRow)
                    {
                        // Iterate over TH cells in the row
                        foreach (Element cellElem in headerRow.ChildElements)
                        {
                            if (cellElem is TableTHElement th)
                            {
                                // ActualText holds the displayed text of the cell
                                string cellText = th.ActualText ?? string.Empty;
                                headerTexts.Add(cellText);
                            }
                        }
                    }
                }

                // Write header texts to a separate text file
                string headerFilePath = Path.Combine(outputFolder, $"Table_{tableIndex}_Header.txt");
                File.WriteAllLines(headerFilePath, headerTexts);
                Console.WriteLine($"Exported header of table {tableIndex} to '{headerFilePath}'.");

                tableIndex++;
            }
        }
    }
}