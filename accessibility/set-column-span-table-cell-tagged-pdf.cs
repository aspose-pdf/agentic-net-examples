// Set Column Span for Table Cell in Tagged PDF
//
// Loads a tagged PDF, finds the first table data cell (TableTDElement) in the structure tree, sets
// its column span to 2, and saves the updated document.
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
        const string inputPath  = "tagged_input.pdf";
        const string outputPath = "tagged_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content of the document
            ITaggedContent taggedContent = doc.TaggedContent;

            // Get the root structure element (no cast required)
            StructureElement root = taggedContent.RootElement;

            // Find all table data cells (TableTDElement) in the structure tree
            var tableCells = root.FindElements<TableTDElement>(true);

            if (tableCells.Count > 0)
            {
                // Example: set column span of the first cell to span 2 columns
                TableTDElement cell = tableCells[0];
                cell.ColSpan = 2; // Correct property name for column span in TableTDElement
                Console.WriteLine("Column span set for the first TableTDElement.");
            }
            else
            {
                Console.WriteLine("No TableTDElement found in the tagged PDF.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
