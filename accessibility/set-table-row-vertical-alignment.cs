// Set Table Row Vertical Alignment in Tagged PDF
//
// Shows how to load a tagged PDF with Aspose.Pdf, create a table element, set the VerticalAlignment
// of a TableTRElement (row), add cells, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input_tagged.pdf";
        const string outputPath = "output_modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Obtain the tagged‑content API; null means the PDF is not tagged
            ITaggedContent taggedContent = doc.TaggedContent;
            if (taggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. No changes will be applied.");
                doc.Save(outputPath);
                return;
            }

            // Root element of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Create a new table element and attach it to the root
            TableElement table = taggedContent.CreateTableElement();
            table.AlternativeText = "Sample table with vertical alignment set on a row.";
            root.AppendChild(table);

            // Create a table row (TableTRElement) using the factory method
            TableTRElement row = taggedContent.CreateTableTRElement();

            // Set the vertical alignment for the entire row
            // Correct enum member is Center (not Middle)
            row.VerticalAlignment = VerticalAlignment.Center;

            // Attach the row to the table
            table.AppendChild(row);

            // Add two cells to the row as an example
            TableTHElement headerCell = taggedContent.CreateTableTHElement();
            headerCell.SetText("Header");
            row.AppendChild(headerCell);

            TableTDElement dataCell = taggedContent.CreateTableTDElement();
            dataCell.SetText("Data");
            row.AppendChild(dataCell);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
