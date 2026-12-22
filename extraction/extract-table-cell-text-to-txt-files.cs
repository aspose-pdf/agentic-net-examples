// Extract Table Cell Text to Individual Files
//
// Loads a PDF, navigates its tagged structure to locate tables, extracts each cell's text, and
// saves the text into separate TXT files named by table and cell index.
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
        const string inputPdf  = "input.pdf";
        const string outputDir = "TableCells";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Access the tagged content (required to work with logical structure)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Find all table elements in the document (recursive search)
            var tables = taggedContent.RootElement.FindElements<TableElement>(true);

            int tableIndex = 1;
            foreach (TableElement table in tables)
            {
                int cellIndex = 1; // Reset cell counter for each table

                // Iterate over possible table sections: THead, TBody, TFoot
                foreach (Element section in table.ChildElements)
                {
                    // Each section can contain rows (TableTRElement)
                    if (section is TableTHeadElement ||
                        section is TableTBodyElement ||
                        section is TableTFootElement)
                    {
                        foreach (Element rowElem in section.ChildElements)
                        {
                            if (rowElem is TableTRElement row)
                            {
                                // Cells are either TH (header) or TD (data) elements
                                foreach (Element cellElem in row.ChildElements)
                                {
                                    string cellText = string.Empty;

                                    if (cellElem is TableTHElement th)
                                        cellText = th.ActualText ?? string.Empty;
                                    else if (cellElem is TableTDElement td)
                                        cellText = td.ActualText ?? string.Empty;

                                    // Build a file name like Table_1_Cell_1.txt
                                    string fileName = $"Table_{tableIndex}_Cell_{cellIndex}.txt";
                                    string filePath = Path.Combine(outputDir, fileName);

                                    // Write the cell text to the file (creates/overwrites)
                                    File.WriteAllText(filePath, cellText);

                                    cellIndex++;
                                }
                            }
                        }
                    }
                }

                tableIndex++;
            }
        }

        Console.WriteLine($"Cell texts have been saved to folder: {outputDir}");
    }
}