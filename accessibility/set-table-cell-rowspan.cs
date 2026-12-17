// Create Tagged PDF Table with RowSpan
//
// Shows how to load a PDF, enable tagged content, build a table structure, set a cell's RowSpan
// property, and save the updated PDF.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content (creates if not present)
                ITaggedContent tagged = doc.TaggedContent;
                tagged.SetLanguage("en-US");
                tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

                // Root of the structure tree
                StructureElement root = tagged.RootElement;

                // Create a new table element
                TableElement table = tagged.CreateTableElement();
                table.AlternativeText = "Sample table with row span";
                root.AppendChild(table);

                // Header row
                TableTHeadElement thead = tagged.CreateTableTHeadElement();
                table.AppendChild(thead);
                TableTRElement headerRow = tagged.CreateTableTRElement();
                thead.AppendChild(headerRow);
                TableTHElement th1 = tagged.CreateTableTHElement();
                th1.SetText("Header 1");
                headerRow.AppendChild(th1);
                TableTHElement th2 = tagged.CreateTableTHElement();
                th2.SetText("Header 2");
                headerRow.AppendChild(th2);

                // Body rows
                TableTBodyElement tbody = tagged.CreateTableTBodyElement();
                table.AppendChild(tbody);

                // First body row with a cell that spans two rows
                TableTRElement bodyRow1 = tagged.CreateTableTRElement();
                tbody.AppendChild(bodyRow1);
                TableTDElement cell1 = tagged.CreateTableTDElement();
                cell1.SetText("RowSpan Cell");
                cell1.RowSpan = 2; // Set RowSpan property
                bodyRow1.AppendChild(cell1);
                TableTDElement cell2 = tagged.CreateTableTDElement();
                cell2.SetText("Cell 1-2");
                bodyRow1.AppendChild(cell2);

                // Second body row (the spanned cell continues)
                TableTRElement bodyRow2 = tagged.CreateTableTRElement();
                tbody.AppendChild(bodyRow2);
                // No cell for the spanned column; add the remaining cell
                TableTDElement cell3 = tagged.CreateTableTDElement();
                cell3.SetText("Cell 2-2");
                bodyRow2.AppendChild(cell3);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}