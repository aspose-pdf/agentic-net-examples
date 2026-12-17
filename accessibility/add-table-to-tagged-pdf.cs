// Insert Table into a Tagged PDF
//
// Demonstrates loading a tagged PDF, creating a table element with a body, row, and cells,
// attaching it to the structure tree, and saving the updated document.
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
        const string outputPath = "output_with_table.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the tagged PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content API
            ITaggedContent tagged = doc.TaggedContent;

            // Optional: set language and title for the document
            tagged.SetLanguage("en-US");
            tagged.SetTitle("Document with Table");

            // Root element of the structure tree (no cast required)
            StructureElement root = tagged.RootElement;

            // Create a new TableElement and attach it to the root
            TableElement table = tagged.CreateTableElement();
            table.AlternativeText = "Sample data table";
            root.AppendChild(table); // AppendChild with one argument

            // Create the table body using the TableElement API (auto‑attached)
            TableTBodyElement tbody = table.CreateTBody();

            // Add a row to the body
            TableTRElement row = tbody.CreateTR();

            // Add cells to the row and set their text
            TableTDElement cell1 = row.CreateTD();
            cell1.SetText("Item A");

            TableTDElement cell2 = row.CreateTD();
            cell2.SetText("42");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with table saved to '{outputPath}'.");
    }
}