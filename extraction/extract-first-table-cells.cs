// Extract First Table Cells from Tagged PDF
//
// Shows how to load a tagged PDF with Aspose.Pdf, locate the first table element, reconstruct its
// cell contents, and write them to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FirstTableCells.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document contains a tagged structure (IsTagged property does not exist)
            if (doc.TaggedContent == null)
            {
                Console.Error.WriteLine("The PDF is not tagged; no table structure can be extracted.");
                return;
            }

            ITaggedContent taggedContent = doc.TaggedContent;
            StructureElement root = taggedContent.RootElement;

            // Find all table elements in the document (recursive search)
            var tables = root.FindElements<TableElement>(true);
            if (tables.Count == 0)
            {
                Console.Error.WriteLine("No tables found in the tagged PDF.");
                return;
            }

            // Work with the first table found
            TableElement firstTable = tables[0];
            StringBuilder sb = new StringBuilder();

            // Helper local function to process a table section (thead, tbody, tfoot)
            void ProcessSection(StructureElement section)
            {
                foreach (Element rowObj in section.ChildElements)
                {
                    if (rowObj is TableTRElement row)
                    {
                        bool firstCell = true;
                        foreach (Element cellObj in row.ChildElements)
                        {
                            if (cellObj is TableTHElement || cellObj is TableTDElement)
                            {
                                // All cell types inherit from StructureElement, which provides ActualText
                                string cellText = ((StructureElement)cellObj).ActualText ?? string.Empty;
                                if (!firstCell) sb.Append('\t'); // Tab separator between cells
                                sb.Append(cellText);
                                firstCell = false;
                            }
                        }
                        sb.AppendLine(); // New line after each row
                    }
                }
            }

            // Process possible sections of the table
            foreach (Element sectionObj in firstTable.ChildElements)
            {
                if (sectionObj is TableTHeadElement ||
                    sectionObj is TableTBodyElement ||
                    sectionObj is TableTFootElement)
                {
                    ProcessSection((StructureElement)sectionObj);
                }
            }

            // Write the reconstructed cell contents to the output text file
            File.WriteAllText(outputPath, sb.ToString());
            Console.WriteLine($"First table cells written to '{outputPath}'.");
        }
    }
}
