// Save the text of each cell from the second table to a plain-text file named SecondTableCells.txt.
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
        const string outputPath = "SecondTableCells.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that the PDF contains a tagged structure
            if (doc.TaggedContent == null)
            {
                Console.Error.WriteLine("Document is not tagged. Table extraction requires a tagged PDF.");
                return;
            }

            ITaggedContent tagged = doc.TaggedContent;

            // Retrieve all tables in document order
            var tables = tagged.RootElement.FindElements<TableElement>(true);

            if (tables.Count < 2)
            {
                Console.Error.WriteLine("Less than two tables found in the document.");
                return;
            }

            // The second table (zero‑based index)
            TableElement secondTable = tables[1];

            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Helper to write a cell's text to the file
                void WriteCellText(StructureElement cell)
                {
                    string text = cell.ActualText ?? string.Empty;
                    writer.WriteLine(text);
                }

                // Process possible table sections: header, body, footer
                foreach (Element section in secondTable.ChildElements)
                {
                    if (section is TableTHeadElement thead)
                    {
                        foreach (Element rowEl in thead.ChildElements)
                        {
                            if (rowEl is TableTRElement row)
                            {
                                foreach (Element cellEl in row.ChildElements)
                                {
                                    if (cellEl is TableTHElement th)
                                        WriteCellText(th);
                                }
                            }
                        }
                    }
                    else if (section is TableTBodyElement tbody)
                    {
                        foreach (Element rowEl in tbody.ChildElements)
                        {
                            if (rowEl is TableTRElement row)
                            {
                                foreach (Element cellEl in row.ChildElements)
                                {
                                    if (cellEl is TableTDElement td)
                                        WriteCellText(td);
                                }
                            }
                        }
                    }
                    else if (section is TableTFootElement tfoot)
                    {
                        foreach (Element rowEl in tfoot.ChildElements)
                        {
                            if (rowEl is TableTRElement row)
                            {
                                foreach (Element cellEl in row.ChildElements)
                                {
                                    if (cellEl is TableTDElement td)
                                        WriteCellText(td);
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"Cell texts from the second table saved to '{outputPath}'.");
        }
    }
}
