// Count Tables in a Tagged PDF and Save to Text File
//
// Loads a PDF, verifies it is a tagged document, extracts all TableElement objects from the
// structure tree, counts them, and writes the total number to a text file.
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
        const string outputPath = "TotalTables.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Determine whether the PDF is tagged by checking TaggedContent.
                if (doc.TaggedContent == null)
                {
                    Console.WriteLine("Document is not a tagged PDF. No tables can be extracted.");
                    File.WriteAllText(outputPath, "0");
                    return;
                }

                // Access the tagged content API.
                ITaggedContent tagged = doc.TaggedContent;

                // Get the root of the structure tree.
                StructureElement root = tagged.RootElement;

                // Recursively find all TableElement objects in the structure.
                var tables = root.FindElements<TableElement>(true);
                int totalTables = tables.Count;

                // Write the total count to the output text file.
                File.WriteAllText(outputPath, totalTables.ToString());

                Console.WriteLine($"Total tables found: {totalTables}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
