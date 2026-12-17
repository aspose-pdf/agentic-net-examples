// Add a Tagged Table to a PDF
//
// Demonstrates loading a tagged PDF, creating a table with header, body, and footer elements,
// attaching it to the structure tree, and saving the updated PDF using Aspose.Pdf.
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

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content and set basic properties
                ITaggedContent tagged = doc.TaggedContent;
                tagged.SetLanguage("en-US");
                tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

                // Root of the structure tree
                StructureElement root = tagged.RootElement;

                // Create a table element and attach it to the root
                TableElement table = tagged.CreateTableElement();
                table.AlternativeText = "Sample data table with header, body, and footer.";
                root.AppendChild(table);

                // ----- Header -----
                TableTHeadElement thead = tagged.CreateTableTHeadElement();
                table.AppendChild(thead);
                TableTRElement headerRow = tagged.CreateTableTRElement();
                thead.AppendChild(headerRow);

                TableTHElement th1 = tagged.CreateTableTHElement();
                th1.SetText("Column A");
                headerRow.AppendChild(th1);

                TableTHElement th2 = tagged.CreateTableTHElement();
                th2.SetText("Column B");
                headerRow.AppendChild(th2);

                // ----- Body -----
                TableTBodyElement tbody = tagged.CreateTableTBodyElement();
                table.AppendChild(tbody);

                for (int i = 1; i <= 3; i++)
                {
                    TableTRElement dataRow = tagged.CreateTableTRElement();
                    tbody.AppendChild(dataRow);

                    TableTDElement td1 = tagged.CreateTableTDElement();
                    td1.SetText($"Row {i} - A");
                    dataRow.AppendChild(td1);

                    TableTDElement td2 = tagged.CreateTableTDElement();
                    td2.SetText($"Row {i} - B");
                    dataRow.AppendChild(td2);
                }

                // ----- Footer -----
                TableTFootElement tfoot = tagged.CreateTableTFootElement();
                table.AppendChild(tfoot);
                TableTRElement footerRow = tagged.CreateTableTRElement();
                tfoot.AppendChild(footerRow);

                TableTDElement footTd1 = tagged.CreateTableTDElement();
                footTd1.SetText("Footer A");
                footerRow.AppendChild(footTd1);

                TableTDElement footTd2 = tagged.CreateTableTDElement();
                footTd2.SetText("Footer B");
                footerRow.AppendChild(footTd2);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Tagged PDF with table saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}