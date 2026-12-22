// Count Tables in a Tagged PDF and Save to Text File
//
// The example opens a PDF, checks if it is tagged, traverses the logical structure to find all
// TableElement objects, and writes the total count to a TXT file.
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
        const string inputPdf = "input.pdf";
        const string outputTxt = "table_count.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        using (Document doc = new Document(inputPdf))
        {
            // Determine if the PDF is tagged by checking the TaggedContent property.
            if (doc.TaggedContent == null)
            {
                File.WriteAllText(outputTxt, "0");
                Console.WriteLine("Document is not tagged; table count set to 0.");
                return;
            }

            ITaggedContent tagged = doc.TaggedContent;
            StructureElement root = tagged.RootElement;

            // Recursively find all TableElement objects in the structure tree.
            var tables = root.FindElements<TableElement>(true);
            int tableCount = tables.Count;

            // Write the count to a text file.
            File.WriteAllText(outputTxt, tableCount.ToString());
            Console.WriteLine($"Detected tables: {tableCount}. Count written to {outputTxt}");
        }
    }
}
