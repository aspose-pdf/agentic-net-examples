// Add Table Footer to Tagged PDF
//
// Demonstrates loading a tagged PDF, creating a table element, adding a table footer with a row and
// cell, and saving the updated document while preserving the accessibility structure.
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
        const string outputPath = "output_with_footer.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the tagged PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional: set language and title for the document
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Create a new table element and attach it to the root
            TableElement table = taggedContent.CreateTableElement();
            table.AlternativeText = "Sample data table with footer";
            root.AppendChild(table);

            // --- Create a table footer using the TableElement API ---
            // The CreateTFoot method returns a TableTFootElement that is automatically attached to the table
            TableTFootElement tFoot = table.CreateTFoot();

            // Create a row (TR) inside the footer
            TableTRElement footRow = tFoot.CreateTR();

            // Create a cell (TD) inside the footer row and set its text
            TableTDElement footCell = footRow.CreateTD();
            footCell.SetText("Footer: Generated on " + DateTime.Now.ToString("yyyy-MM-dd"));

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF with table footer saved to '{outputPath}'.");
    }
}
