// Create Tagged Table in PDF
//
// Shows how to load a PDF, use the ITaggedContent API to create a table element with header and
// body rows, attach it to the structure tree, and save the tagged PDF.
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
        const string outputPath = "output_tagged_table.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Optional: set language and title for the tagged PDF
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree (no cast required)
            StructureElement root = tagged.RootElement;

            // Create a table element using the ITaggedContent factory
            TableElement table = tagged.CreateTableElement();
            table.AlternativeText = "Sample data table";

            // Attach the table to the root element
            root.AppendChild(table);

            // ----- Build table header -----
            TableTHeadElement thead = tagged.CreateTableTHeadElement();
            table.AppendChild(thead);

            TableTRElement headerRow = tagged.CreateTableTRElement();
            thead.AppendChild(headerRow);

            TableTHElement thProduct = tagged.CreateTableTHElement();
            thProduct.SetText("Product");
            headerRow.AppendChild(thProduct);

            TableTHElement thPrice = tagged.CreateTableTHElement();
            thPrice.SetText("Price");
            headerRow.AppendChild(thPrice);

            // ----- Build table body -----
            TableTBodyElement tbody = tagged.CreateTableTBodyElement();
            table.AppendChild(tbody);

            TableTRElement bodyRow = tagged.CreateTableTRElement();
            tbody.AppendChild(bodyRow);

            TableTDElement tdItem = tagged.CreateTableTDElement();
            tdItem.SetText("Widget A");
            bodyRow.AppendChild(tdItem);

            TableTDElement tdCost = tagged.CreateTableTDElement();
            tdCost.SetText("$50");
            bodyRow.AppendChild(tdCost);

            // Save the modified PDF (no PreSave call needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF with table saved to '{outputPath}'.");
    }
}