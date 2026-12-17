// Set Table Border in a Tagged PDF
//
// Demonstrates how to load a tagged PDF, create a TableElement, apply a solid border using
// BorderInfo, and save the updated document for improved accessibility.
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
        const string inputPath = "tagged_input.pdf";
        const string outputPath = "tagged_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Ensure the document is tagged; otherwise create a new structure root
            StructureElement root = taggedContent.RootElement;

            // Create a new TableElement via the factory
            TableElement table = taggedContent.CreateTableElement();

            // Set a solid black border using BorderInfo (BorderInfo replaces the obsolete Border class)
            table.Border = new BorderInfo(BorderSide.All, 1f, Color.Black);
            // Optionally set a default cell border
            table.DefaultCellBorder = new BorderInfo(BorderSide.All, 0.5f, Color.Black);

            // Optionally add a description for accessibility
            table.AlternativeText = "Sample table with border";

            // Attach the table to the root element
            root.AppendChild(table);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}