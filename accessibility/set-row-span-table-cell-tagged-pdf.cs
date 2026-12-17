// Set Row Span for a Table Cell in a Tagged PDF
//
// Demonstrates loading a tagged PDF, locating a table cell element in the logical structure,
// setting its RowSpan property, and saving the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access tagged content; the document must be a tagged PDF
            ITaggedContent tagged = doc.TaggedContent;
            if (tagged == null)
            {
                Console.Error.WriteLine("The document is not tagged.");
                return;
            }

            // Locate the first table cell (TableTDElement) in the structure tree
            var cells = tagged.RootElement.FindElements<TableTDElement>(true);
            if (cells.Count == 0)
            {
                Console.Error.WriteLine("No table cells found in the tagged structure.");
                return;
            }

            // Set the row span for the selected cell (e.g., span 2 rows)
            TableTDElement cell = cells[0];
            cell.RowSpan = 2;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}