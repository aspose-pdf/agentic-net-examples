// Count Total Cells in PDF Tables
//
// Demonstrates how to traverse a tagged PDF's structure tree with Aspose.Pdf to locate all table
// elements and sum the number of header and data cells, then write the total to a text file.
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "TotalCellCount.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        int totalCellCount = 0;

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Tagged PDFs contain a structure tree that can be traversed.
            // The Document.IsTagged property does not exist; use TaggedContent null‑check instead.
            if (doc.TaggedContent != null)
            {
                ITaggedContent taggedContent = doc.TaggedContent;
                StructureElement root = taggedContent.RootElement;

                // Find all Table elements recursively
                var tables = root.FindElements<TableElement>(true);
                foreach (TableElement table in tables)
                {
                    // Count header cells (TH) and data cells (TD) within each table
                    int thCount = table.FindElements<TableTHElement>(true).Count;
                    int tdCount = table.FindElements<TableTDElement>(true).Count;
                    totalCellCount += thCount + tdCount;
                }
            }
            else
            {
                // If the document is not tagged, no structured tables are available
                totalCellCount = 0;
            }
        }

        // Write the total cell count to a text file
        File.WriteAllText(outputTxtPath, totalCellCount.ToString());
        Console.WriteLine($"Total cells across all tables: {totalCellCount}");
        Console.WriteLine($"Result saved to '{outputTxtPath}'.");
    }
}
