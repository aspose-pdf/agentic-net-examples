// Insert Link into Tagged PDF Table Cell
//
// Loads a tagged PDF, creates a table in the structure tree, adds a clickable link element inside a
// table cell, and saves the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.LogicalStructure; // <-- added for TableElement, TableTHeadElement, etc.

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

        using (Document doc = new Document(inputPath))
        {
            // Verify that the PDF is tagged (Document.IsTagged does not exist)
            if (doc.TaggedContent == null)
            {
                Console.Error.WriteLine("The PDF is not tagged. Tagging is required for this operation.");
                return;
            }

            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional: set language and title for the document
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root of the structure tree
            var root = taggedContent.RootElement;

            // Create a table element and attach it to the root
            TableElement table = taggedContent.CreateTableElement();
            table.AlternativeText = "Sample data table with a link";
            root.AppendChild(table);

            // Table header (optional)
            TableTHeadElement thead = taggedContent.CreateTableTHeadElement();
            table.AppendChild(thead);
            TableTRElement headerRow = taggedContent.CreateTableTRElement();
            thead.AppendChild(headerRow);
            TableTHElement th1 = taggedContent.CreateTableTHElement();
            th1.SetText("Item");
            headerRow.AppendChild(th1);
            TableTHElement th2 = taggedContent.CreateTableTHElement();
            th2.SetText("Link");
            headerRow.AppendChild(th2);

            // Table body
            TableTBodyElement tbody = taggedContent.CreateTableTBodyElement();
            table.AppendChild(tbody);

            // First data row
            TableTRElement dataRow = taggedContent.CreateTableTRElement();
            tbody.AppendChild(dataRow);

            // First cell: plain text
            TableTDElement tdItem = taggedContent.CreateTableTDElement();
            tdItem.SetText("Example");
            dataRow.AppendChild(tdItem);

            // Second cell: link element
            TableTDElement tdLink = taggedContent.CreateTableTDElement();

            // Create a LinkElement, set its visible text and hyperlink
            LinkElement link = taggedContent.CreateLinkElement();
            link.SetText("Visit Aspose");
            // Use WebHyperlink for external URLs
            link.Hyperlink = new WebHyperlink("https://www.aspose.com");

            // Attach the link to the table cell
            tdLink.AppendChild(link);
            dataRow.AppendChild(tdLink);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF with link saved to '{outputPath}'.");
    }
}
