// Add Table Header to Tagged PDF
//
// Shows how to load a tagged PDF, create a table element with a header (thead) using the Aspose.Pdf
// tagged content API, attach it to the structure tree, and save the updated document.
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
        const string outputPath = "output_with_table_header.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content API
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional: set language and title for the document
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root of the structure tree (no cast required)
            StructureElement root = taggedContent.RootElement;

            // Create a new Table element via the factory and attach it to the root
            TableElement table = taggedContent.CreateTableElement();
            root.AppendChild(table); // AppendChild with one argument

            // Create the table header using the element method (auto‑attached)
            TableTHeadElement thead = table.CreateTHead();

            // Add a header row
            TableTRElement headerRow = thead.CreateTR();

            // Add header cells (TH elements) and set their text
            TableTHElement th1 = headerRow.CreateTH();
            th1.SetText("Product");

            TableTHElement th2 = headerRow.CreateTH();
            th2.SetText("Price");

            // (Optional) add a body row to illustrate a complete table
            TableTBodyElement tbody = table.CreateTBody();
            TableTRElement bodyRow = tbody.CreateTR();

            TableTDElement td1 = bodyRow.CreateTD();
            td1.SetText("Widget A");

            TableTDElement td2 = bodyRow.CreateTD();
            td2.SetText("$10.00");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF with table header saved to '{outputPath}'.");
    }
}