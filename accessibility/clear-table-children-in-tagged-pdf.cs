// Clear All Children from Table Elements in a Tagged PDF
//
// Shows how to load a tagged PDF, locate every table element in the logical structure tree, remove
// all of its child elements, and save the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output_cleared.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content (must be a tagged PDF)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Get the root of the logical structure tree
            StructureElement root = taggedContent.RootElement;

            // Find all table elements in the structure (recursive search)
            var tables = root.FindElements<TableElement>(true);

            // Clear all children from each table element
            foreach (TableElement table in tables)
            {
                // Remove all child elements (rows, cells, etc.)
                table.ClearChilds();
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}