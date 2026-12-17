// Set Minimum Row Height for Tagged PDF Tables
//
// Loads a tagged PDF, locates all table row elements in the structure tree, sets a minimum row
// height, and saves the updated document.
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
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content of the document
            ITaggedContent tagged = doc.TaggedContent;
            if (tagged == null)
            {
                Console.Error.WriteLine("Document does not contain tagged content.");
                return;
            }

            // Get the root of the structure tree
            StructureElement root = tagged.RootElement;

            // Find all table row elements (TableTRElement) in the structure tree
            var rows = root.FindElements<TableTRElement>(true);

            // Configure the minimum row height for each table row
            foreach (TableTRElement row in rows)
            {
                // Set the desired minimum height (e.g., 20 points)
                row.MinRowHeight = 20;
            }

            // Save the modified PDF (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}