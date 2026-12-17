// Set Table Cell Column Span in a Tagged PDF
//
// Loads a tagged PDF, locates a table cell in the logical structure, sets its ColSpan property,
// updates the cell text, and saves the modified document.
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
        const string inputPath  = "input_tagged.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document is tagged (IsTagged property does not exist; use TaggedContent null‑check)
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not a tagged PDF.");
                return;
            }

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Get the root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Find the first table element in the structure (recursive search)
            var tables = root.FindElements<TableElement>(true);
            if (tables.Count == 0)
            {
                Console.WriteLine("No table elements found in the tagged PDF.");
                return;
            }

            TableElement table = tables[0];

            // Find the first table cell (TD or TH) inside the table
            var cells = table.FindElements<TableCellElement>(true);
            if (cells.Count == 0)
            {
                Console.WriteLine("No table cells found in the table.");
                return;
            }

            // Example: set column span on the first cell
            TableCellElement cell = cells[0];
            cell.ColSpan = 2; // Span two columns

            // Optionally update the cell text to reflect the change
            cell.SetText("Spanned cell");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved with updated ColSpan to '{outputPath}'.");
    }
}
