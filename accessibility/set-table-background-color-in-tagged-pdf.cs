// Set Table Background Color in Tagged PDF
//
// Loads a tagged PDF, finds the first TableElement in the structure tree, sets its background
// color, and saves the modified document.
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
            // Access the tagged content of the document
            ITaggedContent tagged = doc.TaggedContent;

            // Locate the first TableElement in the structure tree (recursive search)
            TableElement table = null;
            var tables = tagged.RootElement.FindElements<TableElement>(true);
            if (tables.Count > 0)
                table = tables[0];

            if (table != null)
            {
                // Set the background color using Aspose.Pdf.Color (cross‑platform)
                table.BackgroundColor = Aspose.Pdf.Color.LightGray;
                Console.WriteLine("Background color applied to TableElement.");
            }
            else
            {
                Console.WriteLine("No TableElement found in the document.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}